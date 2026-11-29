using Quintessential;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using static Quintessential.PartCycleDelegate;

namespace PrimaTriad
{
    public static class Glyph
    {

        static string path = "textures/PrimaTriad/";

        public static PartType Steeping;
        public static HexIndex steepingInput = new(0, 0);
        public static HexIndex steepingOutput = new(1, 0);

        public static PartType Sulfurization;
        public static HexIndex sulfurizationAnimismusHexA = new(-1, 1);
        public static HexIndex sulfurizationAnimismusHexB = new(1, 1);
        public static HexIndex sulfurizationInputA = new(0, 0);
        public static HexIndex sulfurizationInputB = new(1, 0);
        public static HexIndex sulfurizationQuicksilver = new(1, -1);

        public static PartType TriadicWheel;
        private static PartType Neutralization;
        public static HexIndex neutralizationMiddle = new(0, 0);
        public static HexIndex neutralizationA = new(0, 1);
        public static HexIndex neutralizationB = new(-1,0);
        public static HexIndex neutralizationC = new(1,-1);

        public static void AddGlyph()
        {
            Steeping = new()
            {
                cost = 20, // Cost
                isFullHexCover = true, // Is a glyph
                glowTexture = Assets.textures.select.double_glow, // Shadow/glow
                strokeTexture = Assets.textures.select.double_stroke, // Stroke/outline
                glyphHexes = new HexIndex[]
                {
                    steepingInput, steepingOutput,

                },
                permissionCategory = PuzzlePermissions.None,
                CustomPermissionCheck = perms => perms.Contains(PrimaTriad.Instance.GetIdentifier("steeping"))
            };
            PrimaTriad.Instance.AddPartType(Steeping, "steeping");
            PrimaTriad.Instance.AddRecipe(new GlyphRecipe(), Steeping.Id, Steeping.Id);
            QApi.AddPartType(PrimaTriad.Instance, Steeping, "steeping", GlyphRender.SteepingRender);
            QApi.BindGlyphCycle(Steeping, new PartCycleDelegate(PartCycleExecutionType.Normal, GlyphBehaviour.SteepingCode));
            QApi.AddPartTypeToPanel(Steeping, false);
            QApi.AddPuzzlePermission(PrimaTriad.Instance, "steeping");

            Sulfurization = new()
            {
                cost = 30, // Cost
                isFullHexCover = true, // Is a glyph
                glowTexture = AssetLoaderHelper.LoadTexture(path + "sulfurizationGlow"), // Shadow/glow
                strokeTexture = AssetLoaderHelper.LoadTexture(path + "sulfurizationStroke"), // Stroke/outline
                glyphHexes = new HexIndex[]
                {
                    sulfurizationInputA,
                    sulfurizationAnimismusHexA,
                    sulfurizationAnimismusHexB,
                    sulfurizationInputB,
                    sulfurizationQuicksilver

                },
                permissionCategory = PuzzlePermissions.None,
                CustomPermissionCheck = perms => perms.Contains(PrimaTriad.Instance.GetIdentifier("sulfurization"))
            };
            PrimaTriad.Instance.AddPartType(Sulfurization, "sulfurization");
            PrimaTriad.Instance.AddRecipe(new GlyphRecipe(), Sulfurization.Id, Sulfurization.Id);
            QApi.AddPartType(PrimaTriad.Instance, Sulfurization, "sulfurization", GlyphRender.SulfurizationRender);
            QApi.BindGlyphCycle(Sulfurization, new PartCycleDelegate(PartCycleExecutionType.Normal, GlyphBehaviour.SulfurizationCode));
            QApi.AddPartTypeToPanel(Sulfurization, false);
            QApi.AddPuzzlePermission(PrimaTriad.Instance, "sulfurization");

            Neutralization = new()
            {
                cost = 30, // Cost
                isFullHexCover = true, // Is a glyph
                glowTexture = AssetLoaderHelper.LoadTexture(path + "neutralizationGlow"), // Shadow/glow
                strokeTexture = AssetLoaderHelper.LoadTexture(path + "neutralizationStroke"), // Stroke/outline
                glyphHexes = new HexIndex[]
    {
                    neutralizationMiddle,
                    neutralizationA,
                    neutralizationB,
                    neutralizationC
                    

    },
                permissionCategory = PuzzlePermissions.None,
                CustomPermissionCheck = perms => perms.Contains(PrimaTriad.Instance.GetIdentifier("neutralization"))
            };
            PrimaTriad.Instance.AddPartType(Neutralization, "neutralization");
            PrimaTriad.Instance.AddRecipe(new GlyphRecipe(), Neutralization.Id, Neutralization.Id);
            QApi.AddPartType(PrimaTriad.Instance, Neutralization, "neutralization", GlyphRender.NeutralizationRender);
            QApi.BindGlyphCycle(Neutralization, new PartCycleDelegate(PartCycleExecutionType.Normal, GlyphBehaviour.NeutralizationCode));
            QApi.AddPartTypeToPanel(Neutralization, false);
            QApi.AddPuzzlePermission(PrimaTriad.Instance, "neutralization");

            TriadicWheel = new()
            {
                iconTexture = Assets.textures.parts.icons.ravari,
                iconHoverTexture = Assets.textures.parts.icons.ravari_hover,
                cost = 30, // Cost
                isFullHexCover = false, // Is a glyph
                canRotateInSimulation = true,
                isUnique = true,
                isProgrammable = true,
                attachedAtoms = new Dictionary<HexIndex, AtomType>
            {
                {
                    new HexIndex(0, 1),
                    AtomTypes.mors
                },
                {
                    new HexIndex(1, 0),
                    AtomTypes.quicksilver
                },
                {
                    new HexIndex(1, -1),
                    AtomTypes.vitae
                },
                {
                    new HexIndex(0, -1),
                    AtomTypes.mors
                },
                {
                    new HexIndex(-1, 0),
                    AtomTypes.quicksilver
                },
                {
                    new HexIndex(-1, 1),
                    AtomTypes.vitae
                }
            },

                permissionCategory = PuzzlePermissions.None,
                CustomPermissionCheck = perms => perms.Contains(PrimaTriad.Instance.GetIdentifier("triadicWheel")),
            };
            
            PrimaTriad.Instance.AddPartType(TriadicWheel, "triadicWheel");
            PrimaTriad.Instance.AddRecipe(new GlyphRecipe(), TriadicWheel.Id, TriadicWheel.Id);
            QApi.AddPartType(PrimaTriad.Instance, TriadicWheel, "triadicWheel");
            QApi.AddPartTypeToPanel(TriadicWheel, true);
            QApi.AddPuzzlePermission(PrimaTriad.Instance, "triadicWheel");
        }
    }

    public static class GlyphRender
    {
        static string path = "textures/PrimaTriad/";

        static Texture SteepingBase = Assets.textures.parts.projection_glyph.@base;



        static Texture Triad = AssetLoaderHelper.LoadTexture(path + "calcinator_symbols");
        static Texture SulfurizationBase = AssetLoaderHelper.LoadTexture(path + "sulfurizationBase");
        static Texture SulfurizationBowl = AssetLoaderHelper.LoadTexture(path + "sulfurizationBowl");


        static Texture NeutralizationBase = AssetLoaderHelper.LoadTexture(path + "neutralizationBase");

        static Texture DarkMors = AssetLoaderHelper.LoadTexture(path + "symbol_mors");
        static Texture DarkVitae = AssetLoaderHelper.LoadTexture(path + "symbol_vitae");
        static Texture DarkQuicksilver = AssetLoaderHelper.LoadTexture(path + "symbol_quicksilver");

        static Texture DarkAnimismus = AssetLoaderHelper.LoadTexture(path + "symbol_animismus");

        static Texture Salt = Assets.textures.parts.animismus.symbol_salt;
        static Texture Hole = Assets.textures.parts.animismus.input;

        internal static void NeutralizationRender(Part part, Vector2 position, SolutionEditorBase editor, PartRenderer helper)
        {
            helper.RenderBase(NeutralizationBase,NeutralizationBase.GetCenter());
            HexIndex[] hexes = { Glyph.neutralizationA, Glyph.neutralizationB, Glyph.neutralizationC };

            foreach ( HexIndex hex in hexes )
            {
                helper.RenderRotating(Assets.textures.parts.calcinator_bowl, hex, Vector2.Zero);
                helper.RenderUpright(Triad, hex, Vector2.Zero);
            }
            
        }

        internal static void SteepingRender(Part part, Vector2 position, SolutionEditorBase editor, PartRenderer helper)
        {
            Vector2 middle = new Vector2(41f, 48f);
            helper.RenderBase(SteepingBase, middle);
            helper.RenderRotating(Assets.textures.parts.calcinator_bowl, new HexIndex(0, 0), Vector2.Zero);
            helper.RenderUpright(Triad, new HexIndex(0, 0), Vector2.Zero);
            helper.RenderRotating(Assets.textures.parts.projection_glyph.metal_bowl, new HexIndex(1, 0), Vector2.Zero);
            helper.RenderBase(Assets.textures.parts.duplicator_bond, middle + new Vector2(-71.75f, -27f));
        }

        internal static void SulfurizationRender(Part part, Vector2 position, SolutionEditorBase editor, PartRenderer helper)
        {
            helper.RenderBase(SulfurizationBase, new Vector2(SulfurizationBase.GetWidth() / 2, SulfurizationBase.GetHeight() / 2));
            helper.RenderRotating(SulfurizationBowl, Glyph.sulfurizationAnimismusHexA, Vector2.Zero);
            helper.RenderRotating(SulfurizationBowl, Glyph.sulfurizationAnimismusHexB, Vector2.Zero);
            helper.RenderRotating(SulfurizationBowl, Glyph.sulfurizationQuicksilver, Vector2.Zero);
            helper.RenderRotating(Hole, Glyph.sulfurizationInputA, Vector2.Zero);
            helper.RenderRotating(Hole, Glyph.sulfurizationInputB, Vector2.Zero);
            helper.RenderUpright(Salt, Glyph.sulfurizationInputA, Vector2.Zero);
            helper.RenderUpright(Salt, Glyph.sulfurizationInputB, Vector2.Zero);
            helper.RenderUpright(DarkAnimismus, Glyph.sulfurizationAnimismusHexA, Vector2.Zero);
            helper.RenderUpright(DarkAnimismus, Glyph.sulfurizationAnimismusHexB, Vector2.Zero);
            helper.RenderUpright(DarkQuicksilver, Glyph.sulfurizationQuicksilver, Vector2.Zero);
        }
    }

    public class GlyphBehaviour
    {
        static AtomType[] animismusType = new AtomType[] // put this in an API
        {
            AtomTypes.vitae,
            AtomTypes.mors,
        };
        static AtomType[] primaeType = new AtomType[] // put this in an API
        {
            AtomTypes.vitae,
            AtomTypes.mors,
            AtomTypes.quicksilver
        };

        internal static bool NeutralizationCode(Sim sim, Part part, PartSimState simState, GlyphRecipe recipe, bool isCycleStart)
        {

            if (sim.GetAtomReference(part, Glyph.neutralizationA, false, out AtomReference a) && primaeType.Contains(a.atomType) &&
                sim.GetAtomReference(part, Glyph.neutralizationB, false, out AtomReference b) && primaeType.Contains(b.atomType) &&
                sim.GetAtomReference(part, Glyph.neutralizationC, false, out AtomReference c) && primaeType.Contains(c.atomType))
            {
                AtomReference[] references =
                {
                    a, b, c,
                };
                foreach (var input in references)
                {
                    input.atom.atomType = AtomTypes.salt;
                    input.atom.transmutationEffect = new TransmutationEffect(sim.solutionEditor, TransmutationEffectRenderMode.AsEffect, AtomTypes.quicksilver, Assets.textures.atoms.rejection_effect_quicksilver, 7.5f, 0);
                }
            }
            return false;
        }

        internal static bool SteepingCode(Sim sim, Part part, PartSimState simState, GlyphRecipe recipe, bool isCycleStart)
        {
            if (sim.GetAtomReference(part, Glyph.steepingInput, false, out AtomReference input) && primaeType.Contains(input.atomType) && sim.GetAtomReference(part, Glyph.steepingOutput, false, out AtomReference output) && output.atomType == AtomTypes.salt)
            {
                output.atom.atomType = input.atomType;
                output.atom.transmutationEffect = new TransmutationEffect(sim.solutionEditor, TransmutationEffectRenderMode.AsEffect, AtomTypes.quicksilver, Assets.textures.atoms.rejection_effect_quicksilver, 7.5f, 0);
                input.atom.atomType = AtomTypes.salt;
                input.atom.transmutationEffect = new TransmutationEffect(sim.solutionEditor, TransmutationEffectRenderMode.AsEffect, AtomTypes.quicksilver, Assets.textures.atoms.rejection_effect_quicksilver, 7.5f, 0);

            }
            else if (sim.GetAtomReference(part, Glyph.steepingInput, true, out AtomReference wheelInput) && primaeType.Contains(wheelInput.atomType) && sim.GetAtomReference(part, Glyph.steepingOutput, false, out AtomReference wheelOutput) && wheelOutput.atomType == AtomTypes.salt)
            {
                wheelOutput.atom.atomType = wheelInput.atomType;
                wheelOutput.atom.transmutationEffect = new TransmutationEffect(sim.solutionEditor, TransmutationEffectRenderMode.AsEffect, AtomTypes.quicksilver, Assets.textures.atoms.rejection_effect_quicksilver, 7.5f, 0);

            }
            return false;
        }

        internal static bool SulfurizationCode(Sim sim, Part part, PartSimState simState, GlyphRecipe recipe, bool isCycleStart)
        {
            if (sim.GetAtomReference(part, Glyph.sulfurizationAnimismusHexA, true, out AtomReference animismusA) && animismusType.Contains(animismusA.atomType))
            {

                if (!sim.GetAtomReference(part, Glyph.sulfurizationAnimismusHexB, true, out _) && !sim.GetAtomReference(part, Glyph.sulfurizationQuicksilver, true, out _)
                    && sim.GetAtomReference(part, Glyph.sulfurizationInputA, true, out AtomReference saltA) && !saltA.inMultiAtomMolecule && !saltA.isHeldByArm && saltA.atomType == AtomTypes.salt
                    && sim.GetAtomReference(part, Glyph.sulfurizationInputB, true, out AtomReference saltB) && !saltB.inMultiAtomMolecule && !saltB.isHeldByArm && saltB.atomType == AtomTypes.salt)

                {
                    saltA.molecule.RemoveAtom(saltA.pos);
                    saltB.molecule.RemoveAtom(saltB.pos);
                    sim.solutionEditor.consumptionEffects.Add(new ConsumptionEffect(sim.solutionEditor, saltA));
                    sim.solutionEditor.consumptionEffects.Add(new ConsumptionEffect(sim.solutionEditor, saltB));

                    Molecule moleculeA = new Molecule();
                    Atom atom = new Atom(animismusA.atomType);
                    moleculeA.AddAtom(atom, part.GlobalPosFromLocal(Glyph.sulfurizationAnimismusHexB));


                    Molecule moleculeB = new Molecule();
                    Atom quicksilver = new Atom(AtomTypes.quicksilver);
                    moleculeB.AddAtom(quicksilver, part.GlobalPosFromLocal(Glyph.sulfurizationQuicksilver));

                    sim.molecules.Add(moleculeA);
                    sim.molecules.Add(moleculeB);

                    quicksilver.transmutationEffect = new TransmutationEffect(sim.solutionEditor, TransmutationEffectRenderMode.AsEffect, AtomTypes.quicksilver, Assets.textures.atoms.rejection_effect_quicksilver, 7.5f, 0);
                    atom.transmutationEffect = new TransmutationEffect(sim.solutionEditor, TransmutationEffectRenderMode.AsEffect, atom.atomType, Assets.textures.atoms.rejection_effect_quicksilver, 7.5f, 0);
                }
            }
            else if (sim.GetAtomReference(part, Glyph.sulfurizationAnimismusHexB, true, out AtomReference animismusB) && animismusType.Contains(animismusB.atomType))
            {

                if (!sim.GetAtomReference(part, Glyph.sulfurizationAnimismusHexA, true, out _) && !sim.GetAtomReference(part, Glyph.sulfurizationQuicksilver, true, out _)
                    && sim.GetAtomReference(part, Glyph.sulfurizationInputA, true, out AtomReference saltA) && !saltA.inMultiAtomMolecule && !saltA.isHeldByArm && saltA.atomType == AtomTypes.salt
                    && sim.GetAtomReference(part, Glyph.sulfurizationInputB, true, out AtomReference saltB) && !saltB.inMultiAtomMolecule && !saltB.isHeldByArm && saltB.atomType == AtomTypes.salt)

                {
                    saltA.molecule.RemoveAtom(saltA.pos);
                    saltB.molecule.RemoveAtom(saltB.pos);
                    sim.solutionEditor.consumptionEffects.Add(new ConsumptionEffect(sim.solutionEditor, saltA));
                    sim.solutionEditor.consumptionEffects.Add(new ConsumptionEffect(sim.solutionEditor, saltB));

                    Molecule moleculeA = new Molecule();
                    Atom atom = new Atom(animismusB.atomType);
                    moleculeA.AddAtom(atom, part.GlobalPosFromLocal(Glyph.sulfurizationAnimismusHexA));


                    Molecule moleculeB = new Molecule();
                    Atom quicksilver = new Atom(AtomTypes.quicksilver);
                    moleculeB.AddAtom(quicksilver, part.GlobalPosFromLocal(Glyph.sulfurizationQuicksilver));

                    sim.molecules.Add(moleculeA);
                    sim.molecules.Add(moleculeB);

                    quicksilver.transmutationEffect = new TransmutationEffect(sim.solutionEditor, TransmutationEffectRenderMode.AsEffect, AtomTypes.quicksilver, Assets.textures.atoms.rejection_effect_quicksilver, 7.5f, 0);
                    atom.transmutationEffect = new TransmutationEffect(sim.solutionEditor, TransmutationEffectRenderMode.AsEffect, atom.atomType, Assets.textures.atoms.rejection_effect_quicksilver, 7.5f, 0);
                }
            }

            return false;
        }
    }
}
