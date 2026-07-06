using System;
using UnityEngine;
using Verse;
using Verse.AI;
using RimWorld;

namespace Loreweaver
{
    public class DirectControlComponent : MapComponent
    {
        public Pawn PossessedPawn { get; private set; }

        public DirectControlComponent(Map map) : base(map)
        {
        }

        private bool wasDraftedBeforePossession;

        public void Possess(Pawn pawn)
        {
            if (pawn != null && pawn.Map == map)
            {
                PossessedPawn = pawn;
                if (pawn.drafter != null)
                {
                    wasDraftedBeforePossession = pawn.Drafted;
                    pawn.drafter.Drafted = true;
                }
                Messages.Message($"[Loreweaver] Possessed {pawn.Name.ToStringShort}", MessageTypeDefOf.PositiveEvent, false);
            }
        }

        public void Unpossess()
        {
            if (PossessedPawn != null)
            {
                if (PossessedPawn.drafter != null && !wasDraftedBeforePossession)
                {
                    PossessedPawn.drafter.Drafted = false;
                }
                PossessedPawn.jobs?.EndCurrentJob(JobCondition.InterruptForced);
                Messages.Message($"[Loreweaver] Released {PossessedPawn.Name.ToStringShort}", MessageTypeDefOf.NeutralEvent, false);
                PossessedPawn = null;
            }
        }

        public override void MapComponentUpdate()
        {
            base.MapComponentUpdate();

            if (PossessedPawn == null || PossessedPawn.Dead || PossessedPawn.Downed || PossessedPawn.Map != Find.CurrentMap)
            {
                if (PossessedPawn != null) Unpossess();
                return;
            }

            // Optional: Toggle possession off with Escape
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                Unpossess();
                return;
            }

            HandleInputAndMovement();
        }

        private void HandleInputAndMovement()
        {
            int dx = 0;
            int dz = 0;

            if (Input.GetKey(KeyCode.W)) dz += 1;
            if (Input.GetKey(KeyCode.S)) dz -= 1;
            if (Input.GetKey(KeyCode.A)) dx -= 1;
            if (Input.GetKey(KeyCode.D)) dx += 1;

            if (dx != 0 || dz != 0)
            {
                // Calculate a target cell further away in the chosen direction to smooth pathing
                IntVec3 targetCell = PossessedPawn.Position;
                int distance = 10;

                // Find furthest walkable cell in that direction
                for (int i = 1; i <= distance; i++)
                {
                    IntVec3 nextCell = PossessedPawn.Position + new IntVec3(dx * i, 0, dz * i);
                    if (nextCell.InBounds(map) && nextCell.Walkable(map))
                    {
                        targetCell = nextCell;
                    }
                    else
                    {
                        break;
                    }
                }

                if (targetCell != PossessedPawn.Position)
                {
                    Job currentJob = PossessedPawn.CurJob;
                    // Only start a new job if we aren't already going to this distant target
                    if (currentJob == null || currentJob.def != JobDefOf.Goto || currentJob.targetA.Cell != targetCell)
                    {
                        Job gotoJob = JobMaker.MakeJob(JobDefOf.Goto, targetCell);
                        gotoJob.locomotionUrgency = LocomotionUrgency.Sprint; // Max speed for player control
                        PossessedPawn.jobs.StartJob(gotoJob, JobCondition.InterruptForced, null, true, true, null, null, false, false);
                    }
                }
            }
            else
            {
                // If no keys pressed, ensure the pawn stops moving and doesn't auto-wander
                if (PossessedPawn.CurJob != null && PossessedPawn.CurJob.def == JobDefOf.Goto)
                {
                    PossessedPawn.jobs.EndCurrentJob(JobCondition.InterruptForced);
                }
            }
        }
    }
}
