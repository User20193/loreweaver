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

        public void Possess(Pawn pawn)
        {
            if (pawn != null && pawn.Map == map)
            {
                PossessedPawn = pawn;
                Messages.Message($"[Loreweaver] Possessed {pawn.Name.ToStringShort}", MessageTypeDefOf.PositiveEvent, false);
            }
        }

        public void Unpossess()
        {
            if (PossessedPawn != null)
            {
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
            CenterCamera();
        }

        private void HandleInputAndMovement()
        {
            IntVec3 targetCell = PossessedPawn.Position;
            bool moved = false;

            if (Input.GetKey(KeyCode.W))
            {
                targetCell.z += 1;
                moved = true;
            }
            if (Input.GetKey(KeyCode.S))
            {
                targetCell.z -= 1;
                moved = true;
            }
            if (Input.GetKey(KeyCode.A))
            {
                targetCell.x -= 1;
                moved = true;
            }
            if (Input.GetKey(KeyCode.D))
            {
                targetCell.x += 1;
                moved = true;
            }

            if (moved && targetCell != PossessedPawn.Position)
            {
                // Only issue a new job if the cell is walkable and we aren't already going there
                if (targetCell.Walkable(map))
                {
                    Job currentJob = PossessedPawn.CurJob;
                    if (currentJob == null || currentJob.def != JobDefOf.Goto || currentJob.targetA.Cell != targetCell)
                    {
                        Job gotoJob = JobMaker.MakeJob(JobDefOf.Goto, targetCell);
                        // Using LocomotionUrgency.Jog or Sprint for better responsiveness
                        gotoJob.locomotionUrgency = LocomotionUrgency.Jog;
                        PossessedPawn.jobs.StartJob(gotoJob, JobCondition.InterruptForced, null, true, true, null, null, false, false);
                    }
                }
            }
        }

        private void CenterCamera()
        {
            Find.CameraDriver.JumpToCurrentMapLoc(PossessedPawn.DrawPos);
        }
    }
}
