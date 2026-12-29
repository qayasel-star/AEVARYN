# AEVARYN — El legado de los seis sellos

**Seis sellos. Seis guardianes. Una verdad que nunca debió permanecer oculta.**

Repositorio de implementación del RPG de fantasía 3D para Android, desarrollado con Unity 6.7 LTS y C#.

## Reglas de producción
- Juego individual y offline; no requiere servidores ni cuentas.
- No existen compañeros reclutables. Se permite una mascota activa y monturas.
- Seis regiones, 48 escenarios, 100 NPC iniciales (arquitectura ampliable a 150), 160 especies, 19 jefes regionales, 12 mazmorras, 204 habilidades, 4 clases y 12 especializaciones.
- Nivel máximo: 100. Inventario inicial: 40 espacios. Equipamiento: 12 slots.
- El paquete Android instalado debe mantenerse por debajo de 1 GB. Este objetivo solo se considerará cumplido tras medir una compilación real.
- Dirección visual: fantasía épica 3D estilizada de alta calidad; no fotorrealista, no anime, no infantil.
- El protagonista juega solo. No implementar sistemas de compañeros de aventura.

## Estructura
El código Unity se encuentra en `Assets/_AEVARYN/`. Los datos de contenido se mantienen separados de la lógica para que NPC, monstruos, objetos, habilidades y regiones puedan ampliarse mediante definiciones sin reescribir los sistemas.

## Estado honesto
Esta primera entrega establece una base de código versionada en GitHub. Aún debe importarse y compilarse en la versión exacta de Unity 6.7 LTS seleccionada para producción. No se declara validada hasta superar compilación, pruebas automatizadas y pruebas en dispositivos Android.

## Próximos hitos
1. Fundación y servicios centrales.
2. Personaje, movimiento, cámara y controles táctiles.
3. Combate, habilidades, enemigos y jefes.
4. Inventario, equipo, botín, economía y fabricación.
5. Misiones, NPC, diálogos y progresión.
6. Mundo, regiones, streaming de escenarios y contenido.
7. Presentación visual, UI, animación, VFX y audio.
8. Guardado, optimización, pruebas de rendimiento y compilación Android.
