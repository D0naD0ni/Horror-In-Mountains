Markdown
# 🏔️ Horror In Mountains

**Proyecto Integrador - Segundo Parcial (Recuperatorio)**
*Tecnicatura Universitaria en Desarrollo y Producción de Videojuegos - UTN*

Desarrollo de un prototipo *Vertical Slice* funcional de un juego de *Survival Horror* y Sigilo en primera persona, programado en Unity (C#).

## 📌 Características Técnicas del Proyecto
Este repositorio contiene la estructura completa del proyecto, demostrando la aplicación de los siguientes sistemas aprendidos en la cursada:

* **Inteligencia Artificial Avanzada:** Implementación de Máquina de Estados Finita acoplada a un `NavMeshAgent`. La IA incluye patrullaje aleatorio, detección por `Raycast` calculando el cono de visión matemáticamente, temporizador de memoria táctica y sistema "Anti-campeo".
* **Locomoción y Físicas:** Movimiento personalizado en primera persona utilizando `CharacterController` para adaptarse al relieve topográfico.
* **Sistema de Sigilo:** Áreas de *Triggers* (follaje) que modifican los estados globales del jugador para romper las líneas de detección.
* **Audio Tridimensional (3D):** Múltiples canales de `AudioSource` controlando música dinámica (2D interpolado) y efectos espaciales (3D) vinculados a las posiciones de la IA en tiempo real.
* **Arquitectura de Datos:** Uso de `GameManager` y `SceneManager` para controlar el bucle de juego, la interfaz y las condiciones de Victoria/Derrota (*Survival Sequence* final y coreografía matemática del *Jumpscare*).

## 🛠️ Organización del Repositorio
Se priorizó una estructura modular, utilizando **Prefabs** para encapsular todos los elementos interactivos del escenario, separando el código propio de las dependencias y *assets* de terceros.

---
*Desarrollador: Máximo Donato Giovannini*