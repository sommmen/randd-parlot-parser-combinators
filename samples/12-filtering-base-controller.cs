#!/usr/bin/env dotnet

#:package Parlot@1.5.7
#:property PublishAot=false

using System.Globalization;
using System.Linq.Expressions;
using Parlot.Fluent;
using static Parlot.Fluent.Parsers;

var products = new List<Product>
{
    new("Parser Combinators in Practice", "books", 120m, true, 80m),
    new("Pocket Dictionary", "books", 15m, false, 6m),
    new("Mechanical Keyboard", "hardware", 99m, true, 55m),
    new("4K Monitor", "hardware", 349m, true, 250m),
    new("Desk Lamp", "home", 35m, false, 18m)
}.AsQueryable();

var controller = new ProductsController(products);

var filters = args.Length > 0
    ? args
    : new[]
    {
        "price >= 100 and (category == \"books\" or inStock == true)",
        "name contains \"o\" and not inStock == false",
        "costPrice < 100",
        "price >> 5",
        "category == 42"
    };

Console.WriteLine("Sample 12: Filtering base controller");
Console.WriteLine();

foreach (var filter in filters)
{
    var response = controller.Get(filter);

    Console.WriteLine($"GET /products?filter={filter}");
    Console.WriteLine($"  -> {response.StatusCode}");

    if (response.Error is not null)
    {
        Console.WriteLine($"  error: {response.Error}");
    }
    else
    {
        Console.WriteLine($"  predicate: {response.Predicate}");

        foreach (var item in response.Items)
        {
            Console.WriteLine($"  {item}");
        }
    }

    Console.WriteLine();
}

Console.WriteLine("Parsing, binding and compiling stay separate: the grammar only builds a FilterNode tree,");
Console.WriteLine("the binder checks it against the entity type and the allow-list, and the result is an");
Console.WriteLine("Expression<Func<T, bool>> that any IQueryable provider can translate.");

abstract class FilterableController<T>(IQueryable<T> source) where T : class
{
    private const int MaxFilterLength = 1024;

    private static readonly Parser<FilterNode> FilterParser = FilterGrammar.Build();

    protected abstract IReadOnlyCollection<string> FilterableFields { get; }

    public FilterResponse<T> Get(string? filter)
    {
        if (string.IsNullOrWhiteSpace(filter))
        {
            return new FilterResponse<T>(200, source.ToList(), null, null);
        }

        if (filter.Length > MaxFilterLength)
        {
            return Failure($"The filter is too long. The maximum length is {MaxFilterLength} characters.");
        }

        if (!FilterParser.TryParse(filter, out var ast) || ast is null)
        {
            return Failure("The filter is not valid. Expected: field operator value, combined with and, or, not and parentheses.");
        }

        try
        {
            var predicate = new FilterBinder<T>(FilterableFields).Bind(ast);
            return new FilterResponse<T>(200, source.Where(predicate).ToList(), null, predicate);
        }
        catch (FilterException exception)
        {
            return Failure(exception.Message);
        }
    }

    private static FilterResponse<T> Failure(string message) => new(400, [], message, null);
}

sealed class ProductsController(IQueryable<Product> products) : FilterableController<Product>(products)
{
    protected override IReadOnlyCollection<string> FilterableFields { get; } = ["Name", "Category", "Price", "InStock"];
}

static class FilterGrammar
{
    public static Parser<FilterNode> Build()
    {
        var filter = Deferred<FilterNode>();

        var number = Terms.Decimal().Then<object>(static value => value);
        var boolean = Terms.Keyword("true").Then<object>(static _ => true)
            .Or(Terms.Keyword("false").Then<object>(static _ => false));
        var text = Terms.String(StringLiteralQuotes.Double).Then<object>(static span => span.ToString());
        var value = number.Or(boolean).Or(text);

        var field = Terms.Identifier().Then(static span => span.ToString());

        var comparisonOperator = Terms.Text(">=").Then(static _ => FilterOperator.GreaterThanOrEqual)
            .Or(Terms.Text("<=").Then(static _ => FilterOperator.LessThanOrEqual))
            .Or(Terms.Text("!=").Then(static _ => FilterOperator.NotEqual))
            .Or(Terms.Text("==").Then(static _ => FilterOperator.Equal))
            .Or(Terms.Text(">").Then(static _ => FilterOperator.GreaterThan))
            .Or(Terms.Text("<").Then(static _ => FilterOperator.LessThan))
            .Or(Terms.Keyword("contains").Then(static _ => FilterOperator.Contains));

        var comparison = field.And(comparisonOperator).And(value)
            .Then<FilterNode>(static tuple => new ComparisonNode(tuple.Item1, tuple.Item2, tuple.Item3));

        var primary = comparison.Or(Between(Terms.Char('('), filter, Terms.Char(')')));

        var unary = primary.Unary(
            (Terms.Keyword("not"), static operand => new NotNode(operand)));

        var andExpression = unary.LeftAssociative(
            (Terms.Keyword("and"), static (left, right) => new BinaryNode(true, left, right)));

        var orExpression = andExpression.LeftAssociative(
            (Terms.Keyword("or"), static (left, right) => new BinaryNode(false, left, right)));

        filter.Parser = orExpression;

        return filter.Eof();
    }
}

sealed class FilterBinder<T>(IReadOnlyCollection<string> allowedFields) where T : class
{
    private readonly ParameterExpression parameter = Expression.Parameter(typeof(T), "x");

    public Expression<Func<T, bool>> Bind(FilterNode node) => Expression.Lambda<Func<T, bool>>(Build(node), parameter);

    private Expression Build(FilterNode node) => node switch
    {
        ComparisonNode comparison => BindComparison(comparison),
        NotNode not => Expression.Not(Build(not.Operand)),
        BinaryNode { IsAnd: true } binary => Expression.AndAlso(Build(binary.Left), Build(binary.Right)),
        BinaryNode binary => Expression.OrElse(Build(binary.Left), Build(binary.Right)),
        _ => throw new InvalidOperationException("Unsupported filter node.")
    };

    private Expression BindComparison(ComparisonNode comparison)
    {
        var allowed = allowedFields.FirstOrDefault(name => string.Equals(name, comparison.Field, StringComparison.OrdinalIgnoreCase))
            ?? throw new FilterException($"Unknown or non-filterable field '{comparison.Field}'. Allowed: {string.Join(", ", allowedFields)}.");

        var property = typeof(T).GetProperty(allowed)
            ?? throw new FilterException($"Field '{allowed}' does not exist on {typeof(T).Name}.");

        var member = Expression.Property(parameter, property);
        var constant = Expression.Constant(ConvertValue(comparison, property.PropertyType), property.PropertyType);

        return comparison.Operator switch
        {
            FilterOperator.Equal => Expression.Equal(member, constant),
            FilterOperator.NotEqual => Expression.NotEqual(member, constant),
            FilterOperator.GreaterThan => Expression.GreaterThan(member, constant),
            FilterOperator.GreaterThanOrEqual => Expression.GreaterThanOrEqual(member, constant),
            FilterOperator.LessThan => Expression.LessThan(member, constant),
            FilterOperator.LessThanOrEqual => Expression.LessThanOrEqual(member, constant),
            FilterOperator.Contains => Expression.AndAlso(
                Expression.NotEqual(member, Expression.Constant(null, typeof(string))),
                Expression.Call(member, typeof(string).GetMethod(nameof(string.Contains), [typeof(string)])!, constant)),
            _ => throw new InvalidOperationException("Unsupported operator.")
        };
    }

    private static object ConvertValue(ComparisonNode comparison, Type propertyType)
    {
        var isOrdering = comparison.Operator is FilterOperator.GreaterThan or FilterOperator.GreaterThanOrEqual
            or FilterOperator.LessThan or FilterOperator.LessThanOrEqual;

        if (comparison.Operator == FilterOperator.Contains && propertyType != typeof(string))
        {
            throw new FilterException($"'contains' only works on text fields, but '{comparison.Field}' is {propertyType.Name}.");
        }

        if (isOrdering && propertyType != typeof(decimal))
        {
            throw new FilterException($"'{comparison.Field}' is {propertyType.Name} and cannot be compared with ordering operators.");
        }

        if (comparison.Value.GetType() != propertyType)
        {
            throw new FilterException($"'{comparison.Field}' is {propertyType.Name}, but the filter compares it with {comparison.Value.GetType().Name} {Format(comparison.Value)}.");
        }

        return comparison.Value;
    }

    private static string Format(object value) => value is decimal number
        ? number.ToString(CultureInfo.InvariantCulture)
        : value.ToString() ?? string.Empty;
}

abstract record FilterNode;

sealed record ComparisonNode(string Field, FilterOperator Operator, object Value) : FilterNode;

sealed record NotNode(FilterNode Operand) : FilterNode;

sealed record BinaryNode(bool IsAnd, FilterNode Left, FilterNode Right) : FilterNode;

enum FilterOperator
{
    Equal,
    NotEqual,
    GreaterThan,
    GreaterThanOrEqual,
    LessThan,
    LessThanOrEqual,
    Contains
}

sealed class FilterException(string message) : Exception(message);

sealed record FilterResponse<T>(int StatusCode, IReadOnlyList<T> Items, string? Error, Expression<Func<T, bool>>? Predicate);

sealed record Product(string Name, string Category, decimal Price, bool InStock, decimal CostPrice);


