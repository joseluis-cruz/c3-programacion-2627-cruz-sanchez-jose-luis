# UT04 · Actividad 4.6 -- Herencia y constructores

**Criterio de evaluación g):** Se han definido y utilizado clases heredadas.

## 1. Enunciado

Una empresa de alquiler de vehículos necesita gestionar distintos tipos de vehículos de su flota. Todos ellos comparten una serie de características y operaciones, aunque presentan algunas particularidades según el tipo de vehículo.

Desarrolla una jerarquía de clases en la que `Vehiculo` será la clase base y `Turismo` y `Microbus` serán las clases derivadas.

``` text
          Vehiculo
          /      \
     Turismo    Microbus
```

## 2. Clase base: `Vehiculo`

### Propiedades

  Propiedad        Tipo       Descripción
  ---------------- ---------- ------------------------------
  `Modelo`         `string`   Modelo del vehículo.
  `Matricula`      `string`   Matrícula del vehículo.
  `PrecioDiario`   `double`   Precio del alquiler por día.

### Métodos

  ----------------------------------------------------------------------------------------------------------------------------------------
  Método                  Retorno                 Descripción
  ----------------------- ----------------------- ----------------------------------------------------------------------------------------
  `Alquilar(int dias)`    `double`                Devuelve el importe del alquiler multiplicando el número de días por el precio diario.

  `Devolver()`            `void`                  Gestiona la devolución del vehículo. Puede dejarse con el cuerpo vacío.
  ----------------------------------------------------------------------------------------------------------------------------------------

### Constructor

Implementa un constructor que reciba como parámetros el modelo, la matrícula y el precio diario del vehículo e inicialice las propiedades correspondientes.

## 3. Clase derivada: `Turismo`

Hereda de la clase `Vehiculo` y añade los siguientes miembros.

### Propiedades

  Propiedad       Tipo       Descripción
  --------------- ---------- -----------------------------------
  `Combustible`   `string`   Tipo de combustible del vehículo.
  `Transmision`   `string`   Tipo de transmisión del vehículo.

### Constructor

Implementa un constructor que reciba el modelo, la matrícula y el precio diario, reutilizando el constructor de la clase base. No es necesario recibir el combustible ni la transmisión como parámetros.

## 4. Clase derivada: `Microbus`

Hereda de la clase `Vehiculo` y añade los siguientes miembros.

### Propiedades

  -----------------------------------------------------------------------------------------------------------
  Propiedad               Tipo                    Descripción
  ----------------------- ----------------------- -----------------------------------------------------------
  `Franquicia`            `double`                Importe adicional que se aplica al alquiler del microbús.

  -----------------------------------------------------------------------------------------------------------

### Métodos

  --------------------------------------------------------------------------------------------------------------------------
  Método                  Retorno                 Descripción
  ----------------------- ----------------------- --------------------------------------------------------------------------
  `Alquilar(int dias)`    `double`                Devuelve el importe del alquiler, añadiendo el importe de la franquicia.

  --------------------------------------------------------------------------------------------------------------------------

Se deberá sobrescribir el método `Alquilar()` y reutilizar el cálculo realizado por el método de la clase base.

Por ejemplo, si el precio diario es de 80 €, la franquicia es de 200 € y el alquiler es de 3 días, el importe total será 3 × 80 + 200 = 440 €.

### Constructor

Implementa un constructor que reciba el modelo, la matrícula, el precio diario y la franquicia. Deberá reutilizar el constructor de la clase base para inicializar las propiedades heredadas e inicializar también la franquicia.

## 5. Requisitos de implementación

-   Todas las propiedades podrán ser automáticas.
-   Los miembros comunes se definirán exclusivamente en la clase base.
-   Los constructores de las clases derivadas deberán reutilizar el constructor de la clase base.
-   La clase `Microbus` deberá sobrescribir el método `Alquilar()`, reutilizando la implementación de la clase base.
-   Es obligatorio implementar los constructores y los métodos `Alquilar()`. El método `Devolver()` podrá tener el cuerpo vacío.
-   No se exige validar las propiedades ni los parámetros.
-   Cada clase se implementará en un archivo independiente.

## 6. Entrega de la actividad

Los tres archivos deberán alojarse en la siguiente ruta del repositorio:

``` text
src/cs/ut04/actividad_4_6/
```

La estructura de archivos será:

``` text
actividad_4_6/
├── Vehiculo.cs
├── Turismo.cs
└── Microbus.cs
```

Las tres clases pertenecerán al espacio de nombres:

``` csharp
namespace actividad_4_6;
```

La entrega se realizará mediante un único commit:

``` text
UT04A06 - Jerarquía Vehiculo, Turismo y Microbus
```

## TIP -- Reutilización de código mediante herencia

Recuerda que la palabra reservada `base` permite tanto invocar al constructor de la clase base como reutilizar la implementación de sus métodos.
