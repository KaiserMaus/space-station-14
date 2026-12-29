using System.Collections.Generic;
using Content.IntegrationTests.Fixtures;
using Content.Shared.Tag;
using Robust.Shared.Prototypes;

namespace Content.IntegrationTests.Tests._Sunrise.Pirates;

[TestFixture]
public sealed class PirateBountyPartialTagsTest : GameTest
{
    [Test]
    public async Task BountyTagsPreserveInheritedTags()
    {
        var map = await Pair.CreateTestMap();
        var server = Pair.Server;
        var cases = new (string Prototype, string[] Tags)[]
        {
            ("MedicalTechFabCircuitboard", ["Board", "PirateBountyMedicalFabBoard"]),
            ("ArtifactAnalyzerMachineCircuitboard", ["Board", "PirateBountyArtifactAnalyzer"]),
            ("IngotGold", ["Ingot", "ConstructionMaterial", "PirateBountyGoldIngot"]),
            ("IngotGold1", ["Ingot", "ConstructionMaterial", "PirateBountyGoldIngot"]),
            ("BoozeDispenserEmpty", ["Structure", "PirateBountyBoozeDispenser"]),
            ("BoozeDispenser", ["Structure", "PirateBountyBoozeDispenser"]),
        };

        var results = new List<(string Description, bool Present)>();
        await server.WaitPost(() =>
        {
            var entities = server.EntMan;
            var tags = entities.System<TagSystem>();
            foreach (var (prototypeId, expectedTags) in cases)
            {
                var entity = entities.SpawnEntity(prototypeId, map.GridCoords);
                foreach (var tag in expectedTags)
                    results.Add(($"{prototypeId}: {tag}", tags.HasTag(entity, new ProtoId<TagPrototype>(tag))));
            }
        });
        await server.WaitAssertion(() =>
        {
            Assert.Multiple(() =>
            {
                foreach (var (description, present) in results)
                    Assert.That(present, Is.True, description);
            });
        });
    }
}
