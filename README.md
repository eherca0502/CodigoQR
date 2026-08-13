# 📱 Generador y Escáner de Códigos QR

Aplicación de escritorio desarrollada en **C# y Windows Forms** que permite generar, personalizar y escanear códigos QR desde una interfaz gráfica.

El sistema permite crear códigos QR a partir de texto o URLs, agregar un logotipo personalizado, guardar los códigos generados como imágenes PNG y generar códigos QR específicos para redes Wi-Fi.

Además, incorpora un escáner mediante cámara web y permite analizar imágenes que contengan códigos QR. Cuando se detecta una URL, la aplicación puede abrirla en el navegador, incorporando una validación adicional para enlaces que no utilizan HTTPS.

---

## 🚀 Características

### 🔲 Generador de códigos QR

* Generación de códigos QR a partir de texto.
* Generación de códigos QR a partir de URLs.
* Personalización mediante logotipo.
* Cambio y eliminación del logotipo.
* Vista previa del código generado.
* Guardado del código QR en formato PNG.
* Corrección de errores mediante nivel de corrección `Q`.

### 📶 Generador de QR para Wi-Fi

Permite crear códigos QR que contienen la información necesaria para conectarse a una red inalámbrica.

El usuario puede especificar:

* Nombre de la red (SSID).
* Contraseña.
* Tipo de seguridad:

  * WPA
  * WEP
* Si la red es oculta.

El código generado puede guardarse como una imagen PNG.

### 📷 Escáner mediante cámara

La aplicación puede detectar códigos QR utilizando una cámara conectada al equipo.

Incluye:

* Detección automática de cámaras disponibles.
* Selección de la cámara.
* Vista previa en tiempo real.
* Escaneo continuo.
* Detección automática del código QR.
* Visualización del contenido detectado.
* Detención de la cámara.

### 🖼️ Escaneo desde imágenes

También es posible seleccionar una imagen almacenada en el equipo para buscar un código QR.

Formatos compatibles:

```text
PNG
JPG
JPEG
BMP
```

### 🌐 Apertura de URLs

Cuando el código QR contiene una dirección web, el sistema puede abrirla automáticamente utilizando el navegador predeterminado.

Para mayor seguridad, la aplicación identifica si el enlace utiliza:

```text
HTTPS
```

Si el enlace no utiliza HTTPS, se muestra una advertencia antes de abrirlo.

Si el contenido del QR no corresponde a una URL, se muestra directamente al usuario.

---

## 🛠️ Tecnologías utilizadas

* **C#**
* **.NET Framework 4.8**
* **Windows Forms**
* **QRCoder**
* **ZXing.Net**
* **AForge.Video**
* **AForge.Video.DirectShow**
* **System.Drawing**
* **Visual Studio**

---

## 📦 Dependencias

El proyecto utiliza los siguientes paquetes NuGet:

```text
QRCoder 1.7.0
ZXing.Net 0.16.11
AForge.Video 2.2.5
AForge.Video.DirectShow 2.2.5
```

### QRCoder

Utilizado para la generación de códigos QR a partir de texto, URLs y otros contenidos.

### ZXing.Net

Utilizado para la lectura y detección de códigos QR desde imágenes y capturas de cámara.

### AForge.Video

Utilizado para obtener y procesar los frames provenientes de las cámaras conectadas al equipo.

### AForge.Video.DirectShow

Utilizado para detectar y administrar los dispositivos de captura de video disponibles en Windows.

---

## 💻 Requisitos

Para ejecutar el proyecto se requiere:

* Windows.
* Visual Studio.
* .NET Framework 4.8.
* Cámara web para utilizar la función de escaneo mediante cámara.

La cámara no es necesaria para utilizar las funciones de generación de códigos QR o análisis de imágenes.

---

## ⚙️ Instalación

### 1. Clonar el repositorio

```bash
git clone https://github.com/USUARIO/CodigoQR.git
```

### 2. Abrir el proyecto

Abrir la solución:

```text
CodigoQR.sln
```

utilizando Visual Studio.

### 3. Restaurar paquetes NuGet

Visual Studio puede restaurar automáticamente las dependencias del proyecto.

También pueden administrarse desde:

```text
Tools → NuGet Package Manager → Manage NuGet Packages
```

### 4. Compilar

Seleccionar:

```text
Build → Build Solution
```

o utilizar:

```text
Ctrl + Shift + B
```

### 5. Ejecutar

Ejecutar el proyecto desde Visual Studio con:

```text
F5
```

---

## 📁 Estructura del proyecto

```text
CodigoQR/
│
├── CodigoQR/
│   ├── Form1.cs
│   ├── Form1.Designer.cs
│   ├── Form1.resx
│   │
│   ├── FrmWifiQR.cs
│   ├── FrmWifiQR.Designer.cs
│   ├── FrmWifiQR.resx
│   │
│   ├── Program.cs
│   ├── App.config
│   ├── CodigoQR.csproj
│   │
│   └── Properties/
│       ├── AssemblyInfo.cs
│       ├── Resources.resx
│       ├── Resources.Designer.cs
│       ├── Settings.settings
│       └── Settings.Designer.cs
│
└── CodigoQR.sln
```

---

## 🔄 Flujo del generador de QR

```text
        ┌──────────────────────┐
        │ Introducir contenido │
        │   Texto / URL        │
        └──────────┬───────────┘
                   │
                   ▼
        ┌──────────────────────┐
        │ Generar código QR    │
        └──────────┬───────────┘
                   │
                   ▼
        ┌──────────────────────┐
        │ Agregar logotipo     │
        │    (opcional)        │
        └──────────┬───────────┘
                   │
                   ▼
        ┌──────────────────────┐
        │ Vista previa del QR  │
        └──────────┬───────────┘
                   │
                   ▼
        ┌──────────────────────┐
        │ Guardar como PNG     │
        └──────────────────────┘
```

---

## 📷 Flujo del escáner

```text
        ┌────────────────────┐
        │ Seleccionar cámara │
        └─────────┬──────────┘
                  │
                  ▼
        ┌────────────────────┐
        │ Activar cámara     │
        └─────────┬──────────┘
                  │
                  ▼
        ┌────────────────────┐
        │ Capturar frames    │
        └─────────┬──────────┘
                  │
                  ▼
        ┌────────────────────┐
        │ Analizar imagen    │
        │      ZXing         │
        └─────────┬──────────┘
                  │
                  ▼
        ┌────────────────────┐
        │ ¿QR detectado?     │
        └──────┬────────┬────┘
               │        │
              No       Sí
               │        │
               │        ▼
               │   ┌───────────────┐
               │   │ Mostrar datos │
               │   └───────┬───────┘
               │           │
               │           ▼
               │   ┌───────────────┐
               │   │ ¿Es una URL?  │
               │   └───────┬───────┘
               │           │
               │           ▼
               │     Abrir navegador
               │
               └── Continuar escaneando
```

---

## 🔐 Validación de enlaces

Cuando el contenido detectado por el lector corresponde a una URL, el sistema verifica el esquema utilizado.

Los enlaces `HTTPS` pueden abrirse directamente.

Para enlaces que utilizan `HTTP`, se muestra una advertencia al usuario antes de continuar:

```text
El enlace no utiliza HTTPS.
¿Deseas abrirlo de todas formas?
```

Esto proporciona una capa adicional de protección antes de navegar hacia un sitio web no cifrado.

---

## 📶 Formato QR para Wi-Fi

Los códigos QR de Wi-Fi se generan utilizando el formato estándar:

```text
WIFI:T:WPA;S:NombreRed;P:Contraseña;H:false;;
```

Donde:

```text
T = Tipo de seguridad
S = Nombre de la red
P = Contraseña
H = Red oculta
```

Los valores especiales son escapados para evitar problemas cuando el SSID o la contraseña contienen caracteres como:

```text
\
;
,
:
```

---

## 💾 Exportación de códigos

Los códigos QR generados pueden guardarse como imágenes:

```text
PNG
```

El usuario puede seleccionar la ubicación y el nombre del archivo mediante un `SaveFileDialog`.

---

## 🎯 Objetivo del proyecto

El objetivo del proyecto es desarrollar una herramienta práctica para trabajar con códigos QR desde una aplicación de escritorio, combinando **generación, personalización, lectura mediante cámara, análisis de imágenes y generación de códigos para redes Wi-Fi**.

El proyecto permite aplicar conceptos de:

* Programación orientada a objetos.
* Desarrollo de interfaces gráficas.
* Manejo de eventos.
* Procesamiento de imágenes.
* Acceso a dispositivos de captura.
* Generación de códigos QR.
* Lectura y decodificación de códigos.
* Manejo de archivos.
* Validación de URLs.
* Manejo de excepciones.

---

## 🔮 Posibles mejoras

* [ ] Permitir cambiar los colores del código QR.
* [ ] Permitir seleccionar diferentes tamaños de QR.
* [ ] Agregar historial de códigos generados.
* [ ] Permitir exportar a diferentes formatos.
* [ ] Agregar soporte para otros tipos de códigos de barras.
* [ ] Agregar información detallada del QR detectado.
* [ ] Incorporar controles adicionales para URLs.
* [ ] Agregar una interfaz de configuración.
* [ ] Implementar selección de nivel de corrección de errores.
* [ ] Agregar modo oscuro.

---

## 👨‍💻 Autor

**Eduardo Hdz.**

Proyecto desarrollado como práctica de desarrollo de aplicaciones de escritorio utilizando C#, Windows Forms, procesamiento de imágenes e integración de librerías externas.

---


