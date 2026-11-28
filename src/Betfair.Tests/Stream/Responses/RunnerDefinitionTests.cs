using Betfair.Api.Betting.Endpoints.ListMarketBook.Responses;
using Betfair.Stream.Responses;

namespace Betfair.Tests.Stream.Responses;

public class RunnerDefinitionTests
{
    [Theory]
    [InlineData("\"Infinity\"", double.PositiveInfinity)]
    [InlineData("\"-Infinity\"", double.NegativeInfinity)]
    [InlineData("\"NaN\"", double.NaN)]
    [InlineData("4.2", 4.2)]
    public void ChangeMessageWithNonFiniteBspInMarketDefinitionCanBeDeserialized(string bsp, double expected)
    {
        var json = $$$"""
        {"op":"mcm","id":2,"clk":"AAA","pt":1764340852000,"ct":"SUB_IMAGE","mc":[{"id":"1.266096034","img":true,
        "marketDefinition":{"status":"OPEN","runners":[{"id":101,"status":"ACTIVE","sortPriority":1,"bsp":{{{bsp}}}},{"id":102,"status":"ACTIVE","sortPriority":2}]}}]}
        """;

        var result = JsonSerializer.Deserialize(json, SerializerContext.Default.ChangeMessage);

        var runner = result!.MarketChanges![0].MarketDefinition!.Runners!.Single(x => x.SelectionId == 101);
        runner.BspLiability.Should().Be(expected);
    }

    [Theory]
    [InlineData("\"NaN\"", double.NaN)]
    [InlineData("\"Infinity\"", double.PositiveInfinity)]
    public void RunnerChangeWithNonFiniteStartingPricesCanBeDeserialized(string value, double expected)
    {
        var json = $$$"""{"op":"mcm","mc":[{"id":"1.2","rc":[{"id":101,"spn":{{{value}}},"spf":{{{value}}}}]}]}""";

        var result = JsonSerializer.Deserialize(json, SerializerContext.Default.ChangeMessage);

        var runner = result!.MarketChanges![0].RunnerChanges![0];
        runner.StartingPriceNear.Should().Be(expected);
        runner.StartingPriceFar.Should().Be(expected);
    }

    [Theory]
    [InlineData("\"NaN\"", double.NaN)]
    [InlineData("\"Infinity\"", double.PositiveInfinity)]
    [InlineData("\"-Infinity\"", double.NegativeInfinity)]
    public void StartingPricesWithNonFiniteValuesCanBeDeserialized(string value, double expected)
    {
        var json = $$$"""{"nearPrice":{{{value}}},"farPrice":{{{value}}},"actualSP":{{{value}}}}""";

        var result = JsonSerializer.Deserialize(json, SerializerContext.Default.StartingPrices);

        result!.NearPrice.Should().Be(expected);
        result.FarPrice.Should().Be(expected);
        result.ActualSp.Should().Be(expected);
    }
}
