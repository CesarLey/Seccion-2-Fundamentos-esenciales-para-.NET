# 🎯 Fundamentos Esenciales para .NET

[![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?style=flat&logo=dotnet)](https://dotnet.microsoft.com/)
[![C#](https://img.shields.io/badge/C%23-12.0-239120?style=flat&logo=csharp)](https://docs.microsoft.com/en-us/dotnet/csharp/)
[![License](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)

Proyecto educativo que cubre los conceptos fundamentales de C# y .NET, diseñado para aprender las bases del desarrollo con la plataforma .NET moderna.

## 📋 Descripción

Este repositorio contiene ejemplos prácticos y ejercicios que demuestran los conceptos esenciales de C#, incluyendo tipos de datos, programación orientada a objetos, patrones de diseño y prácticas modernas de desarrollo.

## 🚀 Características

- ✅ Ejemplos de tipos de datos básicos
- ✅ Implementación de herencia y polimorfismo
- ✅ Patrón Adaptador (Adapter Pattern)
- ✅ Inyección de dependencias
- ✅ Programación asíncrona
- ✅ Uso de atributos personalizados

## 📁 Estructura del Proyecto

```
CsBases/
│
├── Fundamentals/
│   ├── 02-Tipos-Basicos/          # Tipos de datos primitivos y básicos
│   ├── 04-Herencia/                # Herencia, interfaces y polimorfismo
│   ├── 05-Patron-Adaptador/        # Implementación del patrón Adapter
│   ├── 06-Inyeccion-dependencias/  # Dependency Injection
│   ├── 07-Metodos-Asincronos/      # Async/Await y programación asíncrona
│   └── 08-Atributos/               # Atributos personalizados
│
├── Program.cs                      # Punto de entrada de la aplicación
├── CsBases.csproj                  # Archivo de proyecto
└── CsBases.sln                     # Solución de Visual Studio
```

## 🛠️ Requisitos Previos

- [.NET SDK 10.0](https://dotnet.microsoft.com/download) o superior
- Visual Studio 2022, Visual Studio Code, o Rider
- Git (opcional)

## ⚡ Instalación y Ejecución

### 1. Clonar el repositorio

```bash
git clone https://github.com/CesarLey/Seccion-2-Fundamentos-esenciales-para-.NET.git
cd Seccion-2-Fundamentos-esenciales-para-.NET
```

### 2. Compilar el proyecto

```bash
dotnet build
```

### 3. Ejecutar la aplicación

```bash
dotnet run
```

## 📚 Conceptos Cubiertos

### 1. Tipos Básicos
Exploración de tipos de datos primitivos en C#:
- `int`, `string`, `decimal`, `bool`
- Declaración explícita vs inferencia de tipos (`var`)
- Conversiones de tipos

### 2. Herencia y Polimorfismo
- Implementación de interfaces (`IProduct`)
- Clases base y derivadas
- Métodos virtuales y override
- Uso de `base` para llamar implementaciones padre

### 3. Patrón Adaptador
Implementación del patrón de diseño Adapter:
- `ProductAdapter`: Conversión entre modelos de dominio y DTOs
- Separación de responsabilidades
- Transformación de datos

### 4. Inyección de Dependencias
- Principios de inversión de dependencias
- Inyección a través de constructores
- Interfaces y abstracciones

### 5. Métodos Asíncronos
- Palabras clave `async` y `await`
- Operaciones I/O no bloqueantes
- `Task` y `Task<T>`

### 6. Atributos Personalizados
- Creación de atributos custom
- Reflexión en tiempo de ejecución
- Metadatos de código

## 💡 Ejemplo de Uso

```csharp
// Crear un producto
var laptop = new Product("Laptop", 1200);
Console.WriteLine(laptop.GetDescription());
// Salida: Laptop - $1,200.00

// Crear un producto de servicio
var soporte = new ServiceProduct("Soporte Técnico", 300, 30);
Console.WriteLine(soporte.GetDescription());
// Salida: Soporte técnico - $300.00 - Duración: 30 días

// Usar el patrón Adapter
var product = new Product("Mouse Gamer", 300);
var productDto = ProductAdapter.ToDto(product);
Console.WriteLine($"{productDto.Name} - {productDto.Price:C}, Código: {productDto.Code}");
```

## 🎓 Aprendizaje

Este proyecto está diseñado para ser estudiado en orden, comenzando con los conceptos básicos y avanzando hacia patrones más complejos. Cada carpeta contiene ejemplos específicos que pueden ser ejecutados modificando el archivo `Program.cs`.

## 🤝 Contribuciones

Las contribuciones son bienvenidas. Si deseas mejorar los ejemplos o agregar nuevos conceptos:

1. Fork el proyecto
2. Crea una rama para tu feature (`git checkout -b feature/NuevoConcepto`)
3. Commit tus cambios (`git commit -m 'Agregar nuevo concepto'`)
4. Push a la rama (`git push origin feature/NuevoConcepto`)
5. Abre un Pull Request

## 📝 Licencia

Este proyecto es de código abierto y está disponible bajo la [Licencia MIT](LICENSE).

## 👤 Autor

**Cesar Ley**
- GitHub: [@CesarLey](https://github.com/CesarLey)

## 🌟 Recursos Adicionales

- [Documentación oficial de C#](https://docs.microsoft.com/es-es/dotnet/csharp/)
- [Guía de .NET](https://docs.microsoft.com/es-es/dotnet/core/introduction)
- [Patrones de diseño en C#](https://refactoring.guru/es/design-patterns/csharp)

---

⭐ Si este proyecto te fue útil, considera darle una estrella en GitHub!
