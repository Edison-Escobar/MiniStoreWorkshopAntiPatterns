Refactorización del Proyecto Aplicando Principios SOLID

🧩 Principios SOLID Aplicados

S – Principio de Responsabilidad Única (Single Responsibility Principle)
Cada clase cumple con una única responsabilidad claramente definida.

O – Principio Abierto/Cerrado (Open/Closed Principle)
Las clases están abiertas a la extensión, pero cerradas a la modificación directa.

L – Principio de Sustitución de Liskov (Liskov Substitution Principle)
Las clases derivadas pueden sustituir sin problemas a sus clases base.

I – Principio de Segregación de Interfaces (Interface Segregation Principle)
Las interfaces fueron divididas en contratos específicos para evitar dependencias innecesarias.

D – Principio de Inversión de Dependencias (Dependency Inversion Principle)
Las dependencias se manejan a través de abstracciones (interfaces), no de implementaciones concretas.

🧱 Estructura del Proyecto
📂 ProyectoSOLIDRefactorizado
 ┣ 📂 Domain
 ┃ ┣ 📄 Entitis.cs
 ┃ ┣ 📄 ValueObjects.cs
 ┣ 📂 Application
 ┃ ┣ 📄 Services.cs
 ┣ ┣ 📄 Interfaces.cs
 ┣ 📂 Infrastructure
 ┃ ┣ 📄 Notifications.cs
 ┃ ┣ 📄 Payments.cs
 ┣ ┣ 📄 Persistence.cs
 ┃ ┣ 📄 Shipping.cs
 ┣ 📂 Presentation
 ┃ ┣ 📄 Menu.cs
 ┣ 📄 Program.cs
 ┣ 📄 README.md



👥 Integrantes del Grupo
Nombre Completo							Carné	
Edison Adrian Escobar Pérez				2500446
Roberth Alexander Melendez Sicaja		[Código 2]	
