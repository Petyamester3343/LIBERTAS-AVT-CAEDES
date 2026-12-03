using LIBERTAS_AVT_CAEDES.World;
using Raylib_cs;
using System.Numerics;

namespace LIBERTAS_AVT_CAEDES.Entities
{

    public class Hostage
    {
        public Vector3 Position;
        public float HP = 60f;
        public bool
            Saved, Dead;

        public void Update(float dt, Vector3 playerPos, LabyrinthLevel level)
        {
            if (Saved || Dead) return;

            float dist = Vector3.Distance(Position, playerPos);
            if (dist >= 5.5f || dist <= 1.8f) return;

            List<Vector3> path = Pathfinder.FindPath(Position, playerPos, level.WalkableCells, LabyrinthLevel.CellSize);
            Vector3 tgtWaypoint = path.Count > 1 ? path[1] : playerPos;

            Vector3 dir = tgtWaypoint - Position;
            dir.Y = 0f;
            if (dir.LengthSquared() <= 0.01f) return;

            dir = Vector3.Normalize(dir);
            float step = 4.8f * dt;

            Vector3 tryX = new(Position.X + dir.X * step, 0f, Position.Z);
            if (!level.CollidesWithWorld(tryX, ignoreCovers: false, halfSize: .35f))
                Position.X = tryX.X;

            Vector3 tryZ = new(Position.X, 0f, Position.Z + dir.Z * step);
            if (!level.CollidesWithWorld(tryZ, ignoreCovers: false, halfSize: .35f))
                Position.Z = tryZ.Z;
        }

        public void Draw()
        {
            if (Saved || Dead) return;
            Vector3 center = Position + new Vector3(0, .55f, 0);
            Raylib.DrawSphere(center, .52f, Color.RayWhite);
            Raylib.DrawCylinderWiresEx(center - new Vector3(0, .03f, 0), center + new Vector3(0, .03f, 0),
                .54f, .54f, 16, Color.Black);
        }
    }
}
