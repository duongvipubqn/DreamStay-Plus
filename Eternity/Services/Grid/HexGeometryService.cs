using System;
using System.Collections.Generic;
using DreamStay.Eternity.Models.Grid;

namespace DreamStay.Eternity.Services.Grid
{
    public static class HexGeometryService
    {
        public static readonly (int dq, int dr)[] HexDirections = new (int, int)[]
        {
            (+1, -1),
            (+1,  0),
            ( 0, +1),
            (-1, +1),
            (-1,  0),
            ( 0, -1)
        };

        public static int GetDistance(HexCoordinates a, HexCoordinates b)
        {
            int dq = Math.Abs(a.Q - b.Q);
            int dr = Math.Abs(a.R - b.R);
            int ds = Math.Abs(a.S - b.S);
            return (dq + dr + ds) / 2;
        }

        public static List<HexCoordinates> GetNeighbors(HexCoordinates center)
        {
            var neighbors = new List<HexCoordinates>(6);
            foreach (var dir in HexDirections)
            {
                neighbors.Add(new HexCoordinates(center.Q + dir.dq, center.R + dir.dr));
            }
            return neighbors;
        }

        public static HexCoordinates HexRound(double fracQ, double fracR, double fracS)
        {
            int q = (int)Math.Round(fracQ);
            int r = (int)Math.Round(fracR);
            int s = (int)Math.Round(fracS);

            double qDiff = Math.Abs(q - fracQ);
            double rDiff = Math.Abs(r - fracR);
            double sDiff = Math.Abs(s - fracS);

            if (qDiff > rDiff && qDiff > sDiff)
            {
                q = -r - s;
            }
            else if (rDiff > sDiff)
            {
                r = -q - s;
            }

            return new HexCoordinates(q, r);
        }

        public static List<HexCoordinates> GetLine(HexCoordinates a, HexCoordinates b)
        {
            int n = GetDistance(a, b);
            var results = new List<HexCoordinates>();
            if (n == 0)
            {
                results.Add(a);
                return results;
            }

            for (int i = 0; i <= n; i++)
            {
                double t = (double)i / n;
                double q = a.Q + (b.Q - a.Q) * t;
                double r = a.R + (b.R - a.R) * t;
                double s = a.S + (b.S - a.S) * t;
                results.Add(HexRound(q, r, s));
            }

            return results;
        }

        public static List<HexCoordinates> GetAreaOfEffect(HexCoordinates target, int radius, string shape = "circle")
        {
            var cells = new List<HexCoordinates>();
            if (radius <= 0 || string.Equals(shape, "point", StringComparison.OrdinalIgnoreCase))
            {
                cells.Add(target);
                return cells;
            }

            for (int q = -radius; q <= radius; q++)
            {
                int r1 = Math.Max(-radius, -q - radius);
                int r2 = Math.Min(radius, -q + radius);
                for (int r = r1; r <= r2; r++)
                {
                    cells.Add(new HexCoordinates(target.Q + q, target.R + r));
                }
            }

            return cells;
        }

        public static bool HasLineOfSight(HexCoordinates from, HexCoordinates to, Dictionary<HexCoordinates, TerrainTile> mapTiles)
        {
            if (from == to) return true;

            var path = GetLine(from, to);
            for (int i = 1; i < path.Count - 1; i++)
            {
                if (mapTiles.TryGetValue(path[i], out var tile) && tile.BlocksVision)
                {
                    return false;
                }
            }

            return true;
        }

        public static Dictionary<HexCoordinates, int> GetReachableCells(
            HexCoordinates start,
            int maxBudget,
            Dictionary<HexCoordinates, TerrainTile> mapTiles,
            HashSet<HexCoordinates> occupiedPositions)
        {
            var reachable = new Dictionary<HexCoordinates, int>();
            if (maxBudget <= 0) return reachable;

            var queue = new Queue<(HexCoordinates coord, int dist)>();
            var visited = new HashSet<HexCoordinates> { start };
            queue.Enqueue((start, 0));

            while (queue.Count > 0)
            {
                var current = queue.Dequeue();
                foreach (var dir in HexDirections)
                {
                    var next = new HexCoordinates(current.coord.Q + dir.dq, current.coord.R + dir.dr);

                    if (visited.Contains(next)) continue;
                    if (!mapTiles.TryGetValue(next, out var tile) || !tile.IsPassable) continue;

                    visited.Add(next);
                    int nextDist = current.dist + 1;

                    bool isOccupied = occupiedPositions != null && occupiedPositions.Contains(next);
                    if (!isOccupied)
                    {
                        reachable[next] = nextDist;
                    }

                    if (nextDist < maxBudget && !isOccupied)
                    {
                        queue.Enqueue((next, nextDist));
                    }
                }
            }

            return reachable;
        }
    }
}
