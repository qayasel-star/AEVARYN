# AEVARYN — Estado de producción

## Requisitos bloqueados
- [x] Nombre, subtítulo y lema oficiales.
- [x] Juego individual offline; sin compañeros reclutables.
- [x] Dirección artística 3D estilizada épica.
- [x] Catálogos y cantidades maestras definidos.
- [ ] Proyecto Unity creado y fijado a parche concreto de Unity 6.7 LTS.
- [ ] Importación y compilación de los scripts en Unity.
- [ ] Pruebas automatizadas y de dispositivo.
- [ ] Escenas, modelos, materiales, rigs, animaciones, VFX y audio importados.
- [ ] Verificación de calidad visual en dispositivo Android.
- [ ] Medición real del tamaño instalado (objetivo < 1 GB).
- [ ] APK de prueba.

## Regla de calidad visual
Los diseños aprobados son la referencia de producción, no una autorización para sustituirlos por recursos genéricos. Cada región, capital, escenario, NPC, monstruo, jefe, clase, arma, armadura, mascota y montura debe conservar su identidad visual documentada. Los modelos deben tener siluetas, materiales, proporciones, animaciones y efectos propios según su ficha; reutilizar rigs/materiales base solo cuando no borre su identidad.

## Regla de contenido
- Seis regiones y 48 escenarios: no reducir.
- 100 NPC de lanzamiento y capacidad de datos para 150.
- 160 especies de monstruos.
- 19 jefes regionales y 12 encuentros de mazmorra.
- 204 habilidades.
- 20 mascotas y 20 monturas.
- 4 clases y 12 especializaciones.
- 12 slots de equipo y 40 espacios iniciales de inventario.

## Criterios antes de APK
1. Compilación limpia en Unity Editor.
2. Pruebas EditMode/PlayMode para progresión, combate, inventario, equipo, guardado y carga.
3. Verificación de IDs únicos y referencias válidas de contenido.
4. Validación de escenas y Addressables.
5. Pruebas de memoria, FPS, temperatura, batería y tiempos de carga.
6. Medición de APK/AAB y tamaño instalado en dispositivos representativos.
7. Revisión visual de las seis regiones y de los personajes/monstruos principales en hardware Android.
