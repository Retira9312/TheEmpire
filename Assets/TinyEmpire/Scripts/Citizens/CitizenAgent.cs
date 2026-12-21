using UnityEngine;

namespace TinyEmpire
{
    public sealed class CitizenAgent : MonoBehaviour
    {
        public GridManager grid;
        [Min(0.1f)] public float speed = 1.6f;
        [Min(0.2f)] public float pauseAtDestination = 0.7f;

        private Vector3 target;
        private float pauseTimer;

        private void Start() => PickTarget();

        private void Update()
        {
            if (grid == null) return;
            if (pauseTimer > 0f) { pauseTimer -= Time.deltaTime; return; }

            transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
            Vector3 direction = target - transform.position;
            direction.y = 0f;
            if (direction.sqrMagnitude > 0.001f)
                transform.rotation = Quaternion.Slerp(transform.rotation,
                    Quaternion.LookRotation(direction), 8f * Time.deltaTime);

            if (Vector3.Distance(transform.position, target) < 0.05f)
            {
                pauseTimer = pauseAtDestination;
                PickTarget();
            }
        }

        private void PickTarget()
        {
            if (grid == null) return;
            Vector2Int cell = new Vector2Int(Random.Range(0, grid.width), Random.Range(0, grid.height));
            target = grid.CellToWorld(cell);
        }
    }
}
