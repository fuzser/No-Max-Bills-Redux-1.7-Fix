using HarmonyLib;
using RimWorld;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using Verse;

namespace NoMaxBillsRedux
{
    public class NoMaxBillsReduxMod : Mod
    {
        public NoMaxBillsReduxMod(ModContentPack contentPack) : base(contentPack)
        {
            Harmony harmony = new Harmony("worldleader.no-max-bills-redux-1.7");
            harmony.PatchAll(Assembly.GetExecutingAssembly());
            RaiseBillCountLimitForImprovedWorkbenches.TryApply(harmony);
        }
    }

    [Serializable]
    internal class TranspilerFailedException : Exception
    {
        public TranspilerFailedException(string message) : base(message)
        {
        }
    }

    [HarmonyPatch]
    public static class RaiseBillCountLimitForVanillaBillStackMethods
    {
        [HarmonyTargetMethods]
        public static IEnumerable<MethodBase> BillStackMaxCountRespecters()
        {
            yield return AccessTools.Method(typeof(BillStack), nameof(BillStack.DoListing));
            yield return AccessTools.Method(typeof(ITab_Bills), "FillTab");
        }

        [HarmonyTranspiler]
        public static IEnumerable<CodeInstruction> RaiseBillCountLimit(
            IEnumerable<CodeInstruction> instructions,
            MethodBase method)
        {
            return BillLimitTranspiler.ReplaceSingleLimit(
                instructions,
                BillStack.MaxCount,
                method);
        }
    }

    [HarmonyPatch(typeof(Recipe_ExtractHemogen), "PawnHasEnoughBloodForExtraction")]
    public static class RaiseHemogenExtractionBloodLossLimit
    {
        private const float MaximumBloodLossBeforeExtraction = 0.55f;

        [HarmonyPrefix]
        public static bool UseRaisedBloodLossLimit(Pawn pawn, ref bool __result)
        {
            Hediff? bloodLoss = pawn.health.hediffSet.GetFirstHediffOfDef(HediffDefOf.BloodLoss);
            __result = bloodLoss == null || bloodLoss.Severity < MaximumBloodLossBeforeExtraction;
            return false;
        }
    }

    // ImprovedWorkbenches is optional. This class intentionally has no HarmonyPatch
    // attribute: PatchAll must not try to process a patch with no target method.
    public static class RaiseBillCountLimitForImprovedWorkbenches
    {
        public static void TryApply(Harmony harmony)
        {
            Type? improvedWorkbenches = AccessTools.TypeByName("ImprovedWorkbenches.Main");
            MethodInfo? getMaxBills = improvedWorkbenches == null
                ? null
                : AccessTools.Method(improvedWorkbenches, "GetMaxBills", Type.EmptyTypes);

            if (getMaxBills == null)
            {
                return;
            }

            MethodInfo transpiler = AccessTools.Method(
                typeof(RaiseBillCountLimitForImprovedWorkbenches),
                nameof(RaiseBillCountLimit));
            harmony.Patch(getMaxBills, transpiler: new HarmonyMethod(transpiler));
        }

        public static IEnumerable<CodeInstruction> RaiseBillCountLimit(
            IEnumerable<CodeInstruction> instructions,
            MethodBase method)
        {
            return BillLimitTranspiler.ReplaceSingleLimit(instructions, 125, method);
        }
    }

    internal static class BillLimitTranspiler
    {
        internal static IEnumerable<CodeInstruction> ReplaceSingleLimit(
            IEnumerable<CodeInstruction> instructions,
            long oldLimit,
            MethodBase method)
        {
            bool replaced = false;

            foreach (CodeInstruction instruction in instructions)
            {
                if (!replaced && instruction.LoadsIntegerValue(oldLimit))
                {
                    instruction.opcode = OpCodes.Ldc_I4;
                    instruction.operand = int.MaxValue;
                    replaced = true;
                }

                yield return instruction;
            }

            if (!replaced)
            {
                throw new TranspilerFailedException(
                    $"The transpiler patch for `{method.DeclaringType?.FullName}.{method.Name}` failed to apply.");
            }
        }
    }

    internal static class CodeInstructionExtensions
    {
        internal static bool LoadsIntegerValue(this CodeInstruction instruction, long value)
        {
            return instruction.LoadsIntegerValue(out long actualValue) && value == actualValue;
        }

        private static bool LoadsIntegerValue(this CodeInstruction instruction, out long value)
        {
            int opcode = (int)(uint)(ushort)instruction.opcode.Value;

            if (opcode == 0x001F)
            {
                value = (sbyte)instruction.operand;
                return true;
            }

            if (opcode >= 0x0015 && opcode <= 0x001E)
            {
                value = opcode - 0x0016;
                return true;
            }

            if (opcode == 0x0020)
            {
                value = (int)instruction.operand;
                return true;
            }

            if (opcode == 0x0021)
            {
                value = (long)instruction.operand;
                return true;
            }

            value = -1;
            return false;
        }
    }
}

namespace NoMaxBills
{
    // Better Workbench Management uses this legacy marker type to detect the
    // original No Max Bills mod and switches its own limit from 15 to 125.
    public static class Patch_BillStack_DoListing
    {
    }
}
