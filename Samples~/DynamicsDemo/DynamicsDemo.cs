using Refactor.Dynamics.Unity;
using UnityEngine;

namespace Refactor.Dynamics.Demo
{
    [DisallowMultipleComponent]
    public sealed class DynamicsDemo : MonoBehaviour
    {
        [SerializeField] private Camera demoCamera;
        [SerializeField] private Transform targetMarker;
        [SerializeField] private Transform outputMarker;
        [SerializeField] private DynamicsSpec dynamics = new(1f, 1f, 1f);

        private DynamicsState _output;
        private Rect _controlsRect;
        private float _previousTarget;

        private void OnEnable() => ResetOutput();

        private void Update()
        {
            if (Input.GetMouseButton(0)
                && !_controlsRect.Contains(GuiPosition(Input.mousePosition))
                && TryGetWorldX(Input.mousePosition, out var pointerX))
            {
                SetX(targetMarker, pointerX);
            }

            var dt = Time.deltaTime;
            if (dt <= 0f)
                return;

            var target = targetMarker.position.x;
            var input = new DynamicsState(target, (target - _previousTarget) / dt);
            _output = DynamicsFilter.Step(input, _output, dynamics.ToDef(), dt);
            SetX(outputMarker, _output.Value);
            _previousTarget = target;
        }

        private void OnGUI()
        {
            var def = dynamics.ToDef();
            GUILayout.BeginVertical(GUI.skin.box, GUILayout.Width(320f));
            GUILayout.Label("Refactor.Dynamics 0.1.0");
            var frequency = Slider("Frequency", def.Frequency, 0f, 5f);
            var damping = Slider("Damping", def.Damping, 0f, 2f);
            var response = Slider("Response", def.Response, -2f, 2f);
            if (GUILayout.Button("Reset"))
                ResetOutput();
            GUILayout.EndVertical();

            if (Event.current.type == EventType.Repaint)
                _controlsRect = GUILayoutUtility.GetLastRect();

            if (frequency != def.Frequency || damping != def.Damping || response != def.Response)
                dynamics = new DynamicsSpec(frequency, damping, response);
        }

        private static float Slider(string label, float value, float minimum, float maximum)
        {
            GUILayout.Label($"{label}: {value:F2}");
            return GUILayout.HorizontalSlider(value, minimum, maximum);
        }

        private bool TryGetWorldX(Vector2 screenPosition, out float worldX)
        {
            var plane = new Plane(-demoCamera.transform.forward, targetMarker.position);
            var ray = demoCamera.ScreenPointToRay(screenPosition);
            if (!plane.Raycast(ray, out var distance))
            {
                worldX = 0f;
                return false;
            }

            worldX = ray.GetPoint(distance).x;
            return true;
        }

        private void ResetOutput()
        {
            var target = targetMarker.position.x;
            _previousTarget = target;
            _output = new DynamicsState(target, 0f);
            SetX(outputMarker, target);
        }

        private static Vector2 GuiPosition(Vector2 screenPosition) =>
            new(screenPosition.x, Screen.height - screenPosition.y);

        private static void SetX(Transform marker, float x)
        {
            var position = marker.position;
            position.x = x;
            marker.position = position;
        }
    }
}
