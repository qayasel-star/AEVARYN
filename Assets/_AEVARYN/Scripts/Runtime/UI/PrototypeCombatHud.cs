using UnityEngine;
using AEVARYN.Combat;
using AEVARYN.Player;

namespace AEVARYN.UI
{
    /// <summary>Temporary functional touch HUD. Replace with the approved production UI skin later.</summary>
    public sealed class PrototypeCombatHud : MonoBehaviour
    {
        [SerializeField] private HealthComponent playerHealth;
        [SerializeField] private PlayerDodgeController dodge;
        [SerializeField] private PlayerCombatActions actions;
        private GUIStyle _button, _label, _bar;

        public void Configure(HealthComponent health, PlayerDodgeController dodgeController, PlayerCombatActions combatActions)
        {
            playerHealth = health;
            dodge = dodgeController;
            actions = combatActions;
        }
        private void EnsureStyles()
        {
            if (_button != null) return;
            _button = new GUIStyle(GUI.skin.button) { fontSize = Mathf.Max(14, Screen.width / 48), fontStyle = FontStyle.Bold };
            _label = new GUIStyle(GUI.skin.label) { fontSize = Mathf.Max(13, Screen.width / 58), normal = { textColor = Color.white } };
            _bar = new GUIStyle(GUI.skin.box);
        }

        private void OnGUI()
        {
            EnsureStyles();
            float scale = Mathf.Clamp(Screen.width / 900f, 0.7f, 1.35f);
            float w = 112f * scale, h = 54f * scale, gap = 9f * scale;
            float x = Screen.width - w - 18f * scale;
            float y = Screen.height - h - 20f * scale;
            if (playerHealth != null)
            {
                GUI.Box(new Rect(18, 18, 210 * scale, 18 * scale), GUIContent.none, _bar);
                GUI.color = new Color(0.72f, 0.12f, 0.16f);
                GUI.Box(new Rect(20, 20, 206 * scale * playerHealth.Normalized, 14 * scale), GUIContent.none);
                GUI.color = Color.white;
                GUI.Label(new Rect(18, 39, 220 * scale, 24 * scale), $"VIDA {Mathf.CeilToInt(playerHealth.CurrentHealth)}/{Mathf.CeilToInt(playerHealth.MaxHealth)}", _label);
            }
            if (dodge != null)
            {
                GUI.Box(new Rect(18, 66, 210 * scale, 14 * scale), GUIContent.none, _bar);
                GUI.color = new Color(0.12f, 0.58f, 0.85f);
                GUI.Box(new Rect(20, 68, 206 * scale * (dodge.Stamina / Mathf.Max(1f, dodge.MaxStamina)), 10 * scale), GUIContent.none);
                GUI.color = Color.white;
                GUI.Label(new Rect(18, 83, 220 * scale, 22 * scale), "ENERGÍA", _label);
            }
            if (actions == null) return;
            if (GUI.Button(new Rect(x, y, w, h), "ATAQUE", _button)) actions.UseBasic();
            x -= w + gap;
            if (GUI.Button(new Rect(x, y, w, h), "HABILIDAD 1", _button)) actions.UseSkillOne();
            x -= w + gap;
            if (GUI.Button(new Rect(x, y, w, h), "HABILIDAD 2", _button)) actions.UseSkillTwo();
            x -= w + gap;
            if (GUI.Button(new Rect(x, y, w, h), "ESQUIVA", _button)) actions.Dodge();
            x -= w + gap;
            if (GUI.Button(new Rect(x, y, w, h), "DEFINITIVA", _button)) actions.UseUltimate();
        }
    }
}
