using System;
using UnityEngine;
using UnityEngine.AI;

namespace Dash
{
    public static class DashTargetHelper
    {
        private const float SampleRadius = 0.5f;
        private const float WallCheckHeight = 1f;

        public static Vector3 FindEnd(Vector3 start, Vector3 direction, float distance)
        {
            //1
            float allowedDistance = distance;

            Vector3 target = start + direction * allowedDistance;
            if (NavMesh.SamplePosition(target, out NavMeshHit navMeshHit, SampleRadius, NavMesh.AllAreas))
            {
                return navMeshHit.position;
            }

            NavMesh.Raycast(start, target, out navMeshHit, NavMesh.AllAreas);
            return navMeshHit.position;
        }
    }
}