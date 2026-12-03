# UT04 · Actividad 4.5 – Herencia de clases

**Criterio de evaluación g):** Se han definido y utilizado clases heredadas.

## 1. Enunciado

Una empresa necesita gestionar la información de sus clientes y empleados. Ambos comparten determinados datos personales, pero también presentan características y comportamientos propios.

Para evitar duplicar código, vamos a desarrollar una jerarquía de clases en la que `Contacto` será la clase base (superclase) y `Cliente` y `Empleado` serán las clases derivadas (subclases).

```text
          Contacto
          /      \
     Cliente    Empleado
```

## 2. Clase base: Contacto

Representa a una persona cuyos datos están registrados en la empresa.

### Propiedades

| Propiedad | Tipo | Descripción |
|---|---|---|
| `Nombre` | `string` | Nombre de la persona. |
| `Dni` | `string` | Documento nacional de identidad. |
| `Telefono` | `string` | Teléfono de contacto. |

### Métodos

| Método | Retorno | Descripción |
|---|---|---|
| `ObtenerInfo()` | `string` | Devuelve una cadena con el nombre y el teléfono del contacto. |

## 3. Clase derivada: Cliente

Representa a un cliente de la empresa. Hereda de la clase `Contacto` y añade los siguientes miembros.

### Propiedades

| Propiedad | Tipo | Descripción |
|---|---|---|
| `FormaPago` | `string` | Forma de pago habitual: `"contado"`, `"recibo"` o `"transferencia"`. |
| `AplicaIVA` | `bool` | Indica si se debe aplicar el IVA al cliente. |

### Métodos

| Método | Retorno | Descripción |
|---|---|---|
| `ObtenerInfo()` | `string` | Devuelve una cadena con el nombre, el teléfono y la forma de pago del cliente. |

## 4. Clase derivada: Empleado

Representa a un trabajador de la empresa. Hereda de la clase `Contacto` y añade los siguientes miembros.

### Propiedades

| Propiedad | Tipo | Descripción |
|---|---|---|
| `Departamento` | `string` | Departamento al que pertenece el empleado. |
| `Sueldo` | `double` | Sueldo del empleado. |

### Métodos

| Método | Retorno | Descripción |
|---|---|---|
| `ActualizarSueldo(double incremento)` | `void` | Actualiza el sueldo aplicando el incremento porcentual recibido como parámetro. |
| `ObtenerInfo()` | `string` | Devuelve una cadena con el nombre, el teléfono y el departamento del empleado. |

Por ejemplo, si un empleado tiene un sueldo de 1500 € y se aplica un incremento del 10 %, su nuevo sueldo será de 1650 €.

## 5. Requisitos de implementación

- Los datos de las clases se implementarán mediante propiedades, que podrán ser todas automáticas.
- Los miembros comunes se definirán exclusivamente en la clase base.
- Las clases derivadas deberán sobrescribir el método `ObtenerInfo()`.
- No se exige implementar la funcionalidad de los métodos, aunque hacerlo puede ser un buen ejercicio de repaso. Sí deberán declararse todos los métodos indicados, respetando sus parámetros, tipos de retorno y requisitos de sobrescritura. Los métodos podrán tener una implementación mínima que permita compilar las clases.
- Si se implementa la funcionalidad de `ObtenerInfo()`, las clases derivadas deberán reutilizar la cadena devuelta por el método de la clase base, añadiendo únicamente la información específica de cada clase.
- El formato concreto de la cadena queda a elección del alumno.
- Ninguna de las tres clases mostrará información por consola mediante `Console.WriteLine()`.
- No se exigen constructores específicos ni validaciones adicionales de las propiedades.
- Cada clase se implementará en un archivo independiente, con el mismo nombre que la clase.

## 6. Entrega de la actividad

Los tres archivos deberán alojarse en la siguiente ruta del repositorio:

```text
src/cs/ut04/actividad_4_5/
```

La estructura de archivos será:

```text
actividad_4_5/
├── Contacto.cs
├── Cliente.cs
└── Empleado.cs
```

Las tres clases pertenecerán al espacio de nombres:

```csharp
namespace actividad_4_5;
```

No se requiere un proyecto de consola ni un archivo `Program.cs`.

La entrega se realizará mediante un único commit:

```text
UT04A05 - Jerarquía Contacto, Cliente y Empleado
```

## TIP · Herencia y sobrescritura de métodos

Recuerda lo estudiado en el apartado 4.5 de la unidad:

- `:` permite indicar de qué clase se hereda.
- `virtual` permite que un método pueda ser sobrescrito.
- `override` permite sobrescribir un método heredado.
- `base` permite acceder a la implementación de un método de la clase base.
