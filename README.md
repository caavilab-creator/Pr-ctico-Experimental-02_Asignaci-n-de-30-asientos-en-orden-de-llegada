# 🎢 Sistema de Cola FIFO - Parque de Diversiones

Sistema de asignación de 30 asientos en orden de llegada para una atracción de parque de diversiones, implementado en C# con Programación Orientada a Objetos y arquitectura de 3 capas.

## 📌 Descripción

Este proyecto simula una línea de espera para una atracción en un parque de diversiones, utilizando una **estructura de datos tipo Cola (FIFO - First In, First Out)**. El objetivo es asegurar que cada persona en la cola suba a la atracción en el orden correcto de llegada, con un límite máximo de 30 asientos.

## 🎯 Características Principales

- ✅ **Registro de personas** en orden de llegada (Encolar)
- ✅ **Atención de personas** en orden FIFO (Desencolar)
- ✅ **Visualización del siguiente** en cola
- ✅ **Búsqueda de personas** por número de ticket
- ✅ **Reportería completa** de la cola actual
- ✅ **Control de capacidad** máxima (30 asientos)
- ✅ **Validación de tickets** duplicados

## 🏗️ Arquitectura del Proyecto

El sistema sigue una arquitectura de 3 capas separando la lógica de negocio:

<img width="506" height="233" alt="image" src="https://github.com/user-attachments/assets/a179d908-c969-4623-92a1-9095f691a700" />


### Capas del Sistema

1. **Modelos**: Define las entidades y la estructura de datos
2. **Servicios**: Maneja la lógica de negocio y procesos
3. **Programa Principal**: Coordina y ejecuta el sistema

## 💻 Tecnologías Utilizadas

- **Lenguaje**: C# (.NET 10.0)
- **IDE**: Visual Studio Code
- **Estructura de Datos**: Queue<T> (Cola FIFO)
- **Control de Versiones**: Git + GitHub

## 📖 Uso del Sistema
Al ejecutar el programa, veremos un menú interactivo con las siguientes opciones:

- **Registrar persona en cola** - Ingresa nombre y número de ticket
  
- **Atender persona** - Sube la siguiente persona a la atracción

- **Ver siguiente en cola** - Muestra quién es el próximo en subir

- **Buscar persona por Ticket** - Busca una persona por su número de ticket

- **Ver cantidad de personas en espera** - Muestra el total en cola

- **REPORTERÍA:** Listar toda la cola - Muestra todas las personas en espera

- **Salir del sistema**

## Estructura de Datos: Cola FIFO
- ¿Por qué usar una Cola?
- La estructura FIFO (First In, First Out) es la más adecuada para este problema porque:
- ✅ Respeta el orden de llegada: La primera persona en llegar es la primera en ser atendida
- ✅ Justicia en la atención: Garantiza equidad en el acceso a la atracción
- ✅ Simplicidad: Operaciones eficientes de inserción (Enqueue) y eliminación (Dequeue)
- ✅ Control de flujo: Permite gestionar eficientemente la capacidad limitada
  
## Menu del sistema 
<img width="329" height="198" alt="image" src="https://github.com/user-attachments/assets/a639763c-0ee0-499d-94f0-54647a6b1a5f" />


## 🚀 Cómo Ejecutar el Proyecto

### Requisitos Previos

- [.NET SDK](https://dotnet.microsoft.com/download) (versión 10.0 )
- Visual Studio Code
  
 **Repositorio**
   ```bash
    https://github.com/caavilab-creator/Pr-ctico-Experimental-02_Asignaci-n-de-30-asientos-en-orden-de-llegada.git





