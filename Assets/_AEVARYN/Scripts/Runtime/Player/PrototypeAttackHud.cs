using UnityEngine;
using AEVARYN.Combat;

namespace AEVARYN.Player
{
    public sealed class PrototypeAttackHud : MonoBehaviour
    {
        [SerializeField] private PrototypePlayerAttack attack;
        public void SetAttack(PrototypePlayerAttack value) => attack = value;

        private GUIStyle _buttonStyle;
        private GUIStyle _labelStyle;

        private void OnGUI()
        {
            if (attack == null) return;
            if (_buttonStyle == null)
            {
                _buttonStyle = new GUIStyle(GUI.skin.button) { fontSize = Mathf.Max(16, Screen.height / 38), fontStyle = FontStyle.Bold };
                _labelStyle = new GUIStyle(GUI.skin.label) { fontSize = Mathf.Max(12, Screen.height / 55), normal = { textColor = Color.white } };
            }
            float size = Mathf.Clamp(Screen.height * 0.13f, 74f, 128f);
            Rect button = new Rect(Screen.width - size - 24f, Screen.height - size - 24f, size, size);
            if (GUI.Button(button, "ATACAR", _buttonStyle)) attack.Attack();
            GUI.Label(new Rect(16f, 12f, Screen.width - 32f, 32f),
                "AEVARYN  •  BRUMAVERDE  •  PROTOTIPO JUGABLE", _labelStyle);
        }
    }
}
