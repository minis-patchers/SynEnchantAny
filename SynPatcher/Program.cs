using System;
using Mutagen.Bethesda;
using Mutagen.Bethesda.Skyrim;
using Mutagen.Bethesda.Synthesis;
using Mutagen.Bethesda.FormKeys.SkyrimSE;
using System.Threading.Tasks;

namespace SynPatcher
{
    internal class Program
    {
        public static async Task<int> Main(string[] args)
        {
            return await SynthesisPipeline.Instance
                .AddPatch<ISkyrimMod, ISkyrimModGetter>(RunPatch)
                .SetTypicalOpen(GameRelease.SkyrimSE, "SynSLT.esp")
                .Run(args);
        }
        public static void RunPatch(IPatcherState<ISkyrimMod, ISkyrimModGetter> state)
        {
            foreach (var armo in state.LoadOrder.PriorityOrder.Armor().WinningOverrides())
            {
                if (armo != null && armo.Keywords != null && armo.HasKeyword(Skyrim.Keyword.MagicDisallowEnchanting) && armo.ObjectEffect.IsNull && (armo.VirtualMachineAdapter == null || armo.VirtualMachineAdapter.Scripts.Count == 0))
                {
                    Console.WriteLine($"Patching armor {armo.EditorID}");
                    var narmo = state.PatchMod.Armors.GetOrAddAsOverride(armo);
                    narmo.Keywords!.Remove(Skyrim.Keyword.MagicDisallowEnchanting);
                }
            }
            foreach (var weap in state.LoadOrder.PriorityOrder.Weapon().WinningOverrides())
            {
                if (weap != null && weap.Keywords != null && weap.HasKeyword(Skyrim.Keyword.MagicDisallowEnchanting) && weap.ObjectEffect.IsNull && (weap.VirtualMachineAdapter == null || weap.VirtualMachineAdapter.Scripts.Count == 0))
                {
                    Console.WriteLine($"Patching weapon {weap.EditorID}");
                    var nweap = state.PatchMod.Weapons.GetOrAddAsOverride(weap);
                    nweap.Keywords!.Remove(Skyrim.Keyword.MagicDisallowEnchanting);
                }
            }
        }
    }
}