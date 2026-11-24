using GutenbergParsing.Tests.Data;

namespace GutenbergParsing.Tests;

public class GutenbergParserTests
{
    [Fact]
    public void Block_simple_open()
    {
        // Arrange
        var parser = GutenbergParser.Block;
        const string data = """
                            <!-- wp:paragraph -->
                            <p>Text goes here.</p>
                            <!-- /wp:paragraph -->
                            """;

        // Act
        var result = parser.TryParse(data, out var blocks);
        var block = blocks?.FirstOrDefault();

        // Assert
        Assert.True(result, "Parsing block");
        Assert.NotNull(blocks);
        Assert.Single(blocks);
        Assert.NotNull(block);
        Assert.Equal("paragraph", block.Name);
        Assert.Equal("<p>Text goes here.</p>", block.InnerHTML);
    }

    [Fact]
    public void Block_simple_closed()
    {
        // Arrange
        var parser = GutenbergParser.Block;
        const string data = """
                            <!-- wp:divi/placeholder /-->	
                            """;

        // Act
        var result = parser.TryParse(data, out var blocks);
        var block = blocks?.FirstOrDefault();

        // Assert
        Assert.True(result, "Parsing block");
        Assert.NotNull(blocks);
        Assert.Single(blocks);
        Assert.NotNull(block);
        Assert.Equal("divi/placeholder", block.Name);
        Assert.Null(block.InnerHTML);
        Assert.Empty(block.Children);
    }

    [Fact]
    public void Block_with_attributes_open()
    {
        // Arrange
        var parser = GutenbergParser.Block;
        const string data = """
                            <!-- wp:heading {"level":3} -->
                            <h3 class="wp-block-heading">My Title</h3>
                            <!-- /wp:heading -->
                            """;

        // Act
        var result = parser.TryParse(data, out var blocks);
        var block = blocks?.FirstOrDefault();

        // Assert
        Assert.True(result, "Parsing block");
        Assert.NotNull(blocks);
        Assert.Single(blocks);
        Assert.NotNull(block);
        Assert.Equal("heading", block.Name);
        Assert.NotNull(block.Attributes);
        Assert.Equal(3, block.Attributes.Value<int>("level"));
        Assert.Equal("<h3 class=\"wp-block-heading\">My Title</h3>", block.InnerHTML);
    }

    [Fact]
    public void Block_with_attributes_closed()
    {
        // Arrange
        var parser = GutenbergParser.Block;
        const string data = """
                            <!-- wp:acf/share-buttons {"name":"acf/share-buttons","align":"wide","mode":"auto"} /-->	
                            """;

        // Act
        var result = parser.TryParse(data, out var blocks);
        var block = blocks?.FirstOrDefault();

        // Assert
        Assert.True(result, "Parsing block");
        Assert.NotNull(blocks);
        Assert.Single(blocks);
        Assert.NotNull(block);
        Assert.Equal("acf/share-buttons", block.Name);
        Assert.NotNull(block.Attributes);
        Assert.Equal("acf/share-buttons", block.Attributes.Value<string>("name"));
        Assert.Equal("wide", block.Attributes.Value<string>("align"));
        Assert.Equal("auto", block.Attributes.Value<string>("mode"));
        Assert.Null(block.InnerHTML);
    }

    [Fact(Skip = "Known open problem: an open block followed by a self-closing block lets AnyCharBefore swallow the self-closing comment. See README.")]
    public void Block_WatIsOntspiegeldPlexiglas()
    {
        // Arrange
        var parser = GutenbergParser.Block;


        //< !--wp:acf / image - carousel { "name":"acf/image-carousel","data":{ "gallery":["1314734"],"_gallery":"field_5dbff88cffdea","has_background":"0","_has_background":"field_5edde8bad39d0","has_thumbnail_navigation":"0","_has_thumbnail_navigation":"field_5edde8cdd39d1"},"align":"wide","mode":"auto"} / -->

        //< !--wp:heading-- >
        //< h2 class="wp-block-heading" id="voordelen_van_ontspiegeld_plexiglas">Voordelen van ontspiegeld plexiglas</h2>
        //<!-- /wp:heading -->

        // TODO Above fails due to the .Or on selfclosing/open blocks - it will pick the block end of the next block instead of taking the closed block.
        //      The AnyCharBefore should be limited somehow.
        //      This may be a mess later with nested blocks but oh well.

        // Act
        var result = parser.TryParse(TestData.WatIsOntspiegeldPlexiglas, out var blocks);

        // Assert
        Assert.True(result, "Parsing block");
        Assert.NotNull(blocks);
        Assert.Equal(19, blocks.Count);
    }

    [Fact]
    public void Block_multi_open()
    {
        // Arrange
        var parser = GutenbergParser.Block;
        const string data = """
                            <!-- wp:paragraph -->
                            <p>First text goes here.</p>
                            <!-- /wp:paragraph -->

                            <!-- wp:paragraph -->
                            <p>Second text goes here.</p>
                            <!-- /wp:paragraph -->
                            """;

        // Act
        var result = parser.TryParse(data, out var blocks);

        // Assert
        Assert.True(result, "Parsing block");
        Assert.NotNull(blocks);
        Assert.True(result, "Parsing block");
        Assert.NotNull(blocks);
        Assert.Equal(2, blocks.Count);
    }


    [Fact]
    public void Block_multi_closed()
    {
        // Arrange
        var parser = GutenbergParser.Block;
        const string data = """
                            <!-- wp:divi/placeholder /-->
                            <!-- wp:divi/placeholder /-->
                            """;

        // Act
        var result = parser.TryParse(data, out var blocks);

        // Assert
        Assert.True(result, "Parsing block");
        Assert.NotNull(blocks);
        Assert.Equal(2, blocks.Count);
    }

    [Fact(Skip = "Known open problem: an open block followed by a self-closing block lets AnyCharBefore swallow the self-closing comment. See README.")]
    public void Block_multi_open_closed()
    {
        // Arrange
        var parser = GutenbergParser.Block;
        const string data = """
                            <!-- wp:paragraph -->
                            <p>First text goes here.</p>
                            <!-- /wp:paragraph -->

                            <!-- wp:divi/placeholder /-->	
                            """;

        // Act
        var result = parser.TryParse(data, out var blocks);

        // Assert
        Assert.True(result, "Parsing block");
        Assert.NotNull(blocks);
        Assert.Equal(2, blocks.Count);
    }
}