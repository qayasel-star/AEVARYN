using System;
using System.Collections.Generic;
using System.Linq;

namespace AEVARYN.World
{
    /// <summary>
    /// Canonical launch catalog for Valtherion. IDs are stable; reserved NPC capacity is not
    /// instantiated until additional approved NPC records are authored.
    /// </summary>
    public static class ValtherionRegionCatalog
    {
        public const string RegionId = "REG_VAL";
        public const int MinLevel = 1;
        public const int MaxLevel = 20;
        public const int InitialNpcCount = 20;
        public const int ReservedNpcCapacity = 10;
        public const int CreatureSpeciesCount = 27;

        public static readonly ScenarioRecord[] Scenarios =
        {
            new ScenarioRecord { Id="SCN_VAL_001", Name="Ciudad de Valtherion", SceneKey="VAL_Capital", RecommendedLevel=1,
                VisualBrief="Capital de piedra clara, tejados azules y dorados, murallas cuidadas, castillo dominante, plazas amplias, mercado vivo, estandartes reales y luz cálida. Arquitectura modular medieval noble; lectura clara y siluetas elegantes en pantalla móvil." },
            new ScenarioRecord { Id="SCN_VAL_002", Name="Brumaverde", SceneKey="VAL_Brumaverde", RecommendedLevel=1,
                VisualBrief="Pradera boscosa de inicio, bruma baja matinal, hierba húmeda, robles, flores silvestres y ruinas discretas. Debe sentirse acogedora y misteriosa, con camino legible hacia el primer objetivo." },
            new ScenarioRecord { Id="SCN_VAL_003", Name="Robledal Antiguo", SceneKey="VAL_Robledal", RecommendedLevel=4,
                VisualBrief="Bosque de robles ancestrales con troncos anchos, raíces expuestas, claros de luz volumétrica controlada, musgo, hongos y santuarios naturales. Vegetación por capas y siluetas variadas; no repetir árboles idénticos en primer plano." },
            new ScenarioRecord { Id="SCN_VAL_004", Name="Llanuras de Eldoria", SceneKey="VAL_Eldoria", RecommendedLevel=6,
                VisualBrief="Llanuras abiertas de hierba dorada y verde, colinas suaves, molinos y restos de antiguas calzadas. Horizonte amplio, puntos de referencia visibles y encuentros separados para facilitar lectura del combate." },
            new ScenarioRecord { Id="SCN_VAL_005", Name="Colinas de los Susurros", SceneKey="VAL_WhisperHills", RecommendedLevel=9,
                VisualBrief="Colinas onduladas con rocas erosionadas, árboles inclinados por el viento, niebla distante y monolitos antiguos. Contraste de luz y sombra sin oscurecer el terreno jugable." },
            new ScenarioRecord { Id="SCN_VAL_006", Name="Río de Cristal", SceneKey="VAL_CrystalRiver", RecommendedLevel=12,
                VisualBrief="Río transparente de reflejos azulados, cascadas pequeñas, puentes de piedra y cristales naturales incrustados en las orillas. Agua optimizada, reflejos selectivos y rutas de ribera legibles." },
            new ScenarioRecord { Id="SCN_VAL_007", Name="Fortaleza Abandonada", SceneKey="VAL_AbandonedFortress", RecommendedLevel=15,
                VisualBrief="Fortaleza real en ruinas, piedra clara agrietada, estandartes desgarrados, patios derrumbados, torres y pasadizos. Mantener la escala monumental y rutas de combate claras; ambientación de historia perdida." },
            new ScenarioRecord { Id="SCN_VAL_008", Name="Catacumbas del Rey", SceneKey="VAL_KingCatacombs", RecommendedLevel=18, IsDungeon=true,
                VisualBrief="Necrópolis subterránea de piedra antigua, criptas reales, sarcófagos ornamentados, relieves de memoria, antorchas azuladas y cámaras ceremoniales. Oscuridad legible, niebla localizada y foco visual en el trono sepultado." }
        };

        public static readonly string[] NpcIds =
        {
            "NPC_VAL_001","NPC_VAL_002","NPC_VAL_003","NPC_VAL_004","NPC_VAL_005",
            "NPC_VAL_006","NPC_VAL_007","NPC_VAL_008","NPC_VAL_009","NPC_VAL_010",
            "NPC_VAL_011","NPC_VAL_012","NPC_VAL_013","NPC_VAL_014","NPC_VAL_015",
            "NPC_VAL_016","NPC_VAL_017","NPC_VAL_018","NPC_VAL_019","NPC_VAL_020"
        };

        public static readonly string[] NpcNames =
        {
            "Aldric","Elowen","Garrick","Miriel","Capitán Edric","Seraphine","Thoren","Lysandra","Borin","Evelia",
            "Maelor","Kaelen","Roswyn","Darius","Nessa","Ormund","Vaelis","Brynn","Isolde","Rowan"
        };

        public static readonly string[] CreatureIds = Enumerable.Range(1, CreatureSpeciesCount)
            .Select(i => $"MON_VAL_{i:000}").ToArray();

        public static readonly BossEncounterRecord[] RegionalBosses =
        {
            new BossEncounterRecord { BossId="BOSS_VAL_MALAKAR", Name="Malakar — Rey Sepultado", ArenaScenarioId="SCN_VAL_008", RecommendedLevel=20,
                ArenaVisualBrief="Sala funeraria real de escala colosal, trono sepultado, relieves de memoria y sello antiguo visible como foco del encuentro.",
                EncounterBrief="Jefe guardián asociado al sello de la memoria. Combate por fases con avisos legibles, ataques de área y ventanas de respuesta; patrones finales sujetos a la ficha de combate aprobada." },
            new BossEncounterRecord { BossId="BOSS_VAL_DRAGON_RUINS", Name="Dragón de las Ruinas", ArenaScenarioId="SCN_VAL_007", RecommendedLevel=17,
                ArenaVisualBrief="Patio fortificado derrumbado con torres rotas, piedra clara y espacio suficiente para ataques de gran alcance.",
                EncounterBrief="Jefe volador de gran silueta; alterna presión aérea y aterrizajes. Las zonas de impacto deben anticiparse visualmente." },
            new BossEncounterRecord { BossId="BOSS_VAL_ROOT_QUEEN", Name="Reina de las Raíces", ArenaScenarioId="SCN_VAL_003", RecommendedLevel=13,
                ArenaVisualBrief="Claro antiguo rodeado por robles, raíces elevadas y vegetación bioluminiscente moderada.",
                EncounterBrief="Jefa vegetal que controla el espacio con raíces y brotes; los ataques deben distinguirse del follaje ambiental." },
            new BossEncounterRecord { BossId="BOSS_VAL_CORRUPT_TREANT", Name="Treant Corrompido", ArenaScenarioId="SCN_VAL_005", RecommendedLevel=10,
                ArenaVisualBrief="Anfiteatro natural de colinas y monolitos, con terreno despejado para leer sus extremidades y embestidas.",
                EncounterBrief="Enemigo pesado de madera ancestral corrompida; golpes lentos, barridos y raíces de área con señales previas claras." }
        };

        public static readonly string[] ReservedNpcIds =
            Enumerable.Range(21, 10).Select(i => $"NPC_VAL_{i:000}").ToArray();

        public static bool Validate(out string error)
        {
            var ids = new HashSet<string>(StringComparer.Ordinal);
            foreach (var scenario in Scenarios)
            {
                if (scenario == null || string.IsNullOrWhiteSpace(scenario.Id) || !ids.Add(scenario.Id))
                { error = "Valtherion contains a missing or duplicate scenario ID."; return false; }
            }

            if (Scenarios.Length != 8 || NpcIds.Length != InitialNpcCount ||
                NpcNames.Length != InitialNpcCount || CreatureIds.Length != CreatureSpeciesCount ||
                ReservedNpcIds.Length != ReservedNpcCapacity || RegionalBosses.Length != 4)
            { error = "Valtherion catalog counts do not match the approved production baseline."; return false; }

            for (int i = 0; i < NpcIds.Length; i++)
                if (NpcIds[i] != $"NPC_VAL_{i + 1:000}" || string.IsNullOrWhiteSpace(NpcNames[i]))
                { error = $"Invalid Valtherion NPC record at index {i}."; return false; }

            var contentIds = new HashSet<string>(StringComparer.Ordinal);
            foreach (var id in NpcIds)
                if (!contentIds.Add(id)) { error = $"Duplicate NPC ID: {id}"; return false; }
            foreach (var id in ReservedNpcIds)
                if (!contentIds.Add(id)) { error = $"Reserved NPC ID collides: {id}"; return false; }
            foreach (var id in CreatureIds)
                if (!contentIds.Add(id)) { error = $"Duplicate creature ID: {id}"; return false; }

            for (int i = 0; i < CreatureIds.Length; i++)
                if (CreatureIds[i] != $"MON_VAL_{i + 1:000}")
                { error = $"Invalid Valtherion creature ID at index {i}."; return false; }

            for (int i = 0; i < ReservedNpcIds.Length; i++)
                if (ReservedNpcIds[i] != $"NPC_VAL_{i + 21:000}")
                { error = $"Invalid reserved Valtherion NPC ID at index {i}."; return false; }

            foreach (var boss in RegionalBosses)
                if (boss == null || !Scenarios.Any(s => s.Id == boss.ArenaScenarioId))
                { error = "A Valtherion boss references a missing or unknown arena."; return false; }

            var bossIds = new HashSet<string>(StringComparer.Ordinal);
            foreach (var boss in RegionalBosses)
                if (boss == null || string.IsNullOrWhiteSpace(boss.BossId) || !bossIds.Add(boss.BossId))
                { error = "Valtherion contains a missing or duplicate boss ID."; return false; }

            error = null;
            return true;
        }
    }
}
