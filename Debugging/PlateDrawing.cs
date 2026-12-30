using UnityEngine;

namespace GekosBetterArmour.Debugging
{
    static class PlateDrawing
    {
        private const string OBJECT_NAME = "Plate Drawing";

        public static void Update(ArmorPlateCollider plate, Bounds bounds)
        {
            Transform drawing = plate.transform.Find(OBJECT_NAME);
            if (drawing == null)
            {
                if (!DebugSettings.ShowPlates.Value) return;
                drawing = Create(plate.transform);
            }

            drawing.gameObject.SetActive(DebugSettings.ShowPlates.Value);
            drawing.localPosition = bounds.center;
            drawing.localScale = bounds.size;
        }

        private static Transform Create(Transform parent)
        {
            GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.name = OBJECT_NAME;
            Object.DestroyImmediate(cube.GetComponent<Collider>());
            cube.GetComponent<Renderer>().material = new Material(Shader.Find("Sprites/Default")) { color = new Color(1, 0.3f, 0, 0.4f) };
            cube.transform.SetParent(parent, false);
            return cube.transform;
        }
    }
}
