


CREATE TABLE IF NOT EXISTS "Habilidades" (
    "HabilidadId" SERIAL PRIMARY KEY,
    "Nombre" VARCHAR(50) NOT NULL,
    "Nivel" INTEGER CHECK ("Nivel" BETWEEN 1 AND 100),
    "Categoria" VARCHAR(50)
);
```

---



CREATE TABLE IF NOT EXISTS "ContactMessages" (
    "Id" SERIAL PRIMARY KEY,
    "Nombre" VARCHAR(100) NOT NULL,
    "Email" VARCHAR(150) NOT NULL,
    "Asunto" VARCHAR(150) NOT NULL,
    "Mensaje" VARCHAR(2000) NOT NULL,
    "FechaEnvio" TIMESTAMP WITH TIME ZONE DEFAULT (now() AT TIME ZONE 'UTC')
);
```

---

## 🟦 **3. Tabla Categorias**

```sql

CREATE TABLE IF NOT EXISTS "Categorias" (
  "CategoriaId" SERIAL PRIMARY KEY,
  "Nombre" VARCHAR(50) NOT NULL,
  "Descripcion" VARCHAR(200)
);
```

---


CREATE TABLE IF NOT EXISTS "Proyectos" (
    "ProyectoId" SERIAL PRIMARY KEY,
    "Titulo" VARCHAR(100) NOT NULL,
    "Descripcion" VARCHAR(500),
    "Tecnologias" VARCHAR(200),
    "UrlImagen" VARCHAR(300),
    "UrlDemo" VARCHAR(300),
    "UrlGithub" VARCHAR(300),
    "FechaCreacion" DATE,
    "Activo" BOOLEAN DEFAULT TRUE,
    "CategoriaId" INTEGER,
    CONSTRAINT "FK_Proyectos_Categorias"
        FOREIGN KEY ("CategoriaId") REFERENCES "Categorias" ("CategoriaId")
);
```


CREATE TABLE IF NOT EXISTS "Certificaciones" (
  "CertificacionId" SERIAL PRIMARY KEY,
  "NombreCertificacion" VARCHAR(100) NOT NULL,
  "Institucion" VARCHAR(100) NOT NULL,
  "FechaObtencion" DATE,
  "UrlCredencial" VARCHAR(300),
  "Estado" BOOLEAN DEFAULT TRUE
);
```

---

INSERT INTO "Habilidades" ("Nombre","Nivel","Categoria")
VALUES
('C#', 85, 'Backend'),
('ASP.NET Core', 80, 'Backend '),
('PostgreSQL', 75, 'Database'),
('JavaScript', 70, 'Frontend'),
('HTML/CSS', 90, 'Frontend');
```

---

INSERT INTO "Categorias" ("Nombre","Descripcion") VALUES
('Web','Aplicaciones web'),
('Móvil','Aplicaciones móviles'),
('Desktop','Aplicaciones de escritorio'),
('API','Servicios y APIs');
```

---

INSERT INTO "Proyectos" (
    "Titulo","Descripcion","Tecnologias","UrlImagen",
    "UrlDemo","UrlGithub","FechaCreacion","Activo","CategoriaId"
)
VALUES
('Sistema de Ventas', 'Sistema web para gestión de ventas e inventario',
 'ASP.NET Core, PostgreSQL, Bootstrap', 'sistema_ventas.jpg',
 'https://demo.ejemplo.com', 'https://github.com/usuario/sistema-ventas',
 '2024-01-15', TRUE, 1),

('Blog Personal', 'Blog con sistema de comentarios y categorías',
 'C#, EF Core, Razor Pages', 'blog.jpg',
 NULL, 'https://github.com/usuario/blog',
 '2024-03-20', TRUE, 1);
```

---


INSERT INTO "ContactMessages" ("Nombre","Email","Asunto","Mensaje")
VALUES ('Prueba', 'prueba@ejemplo.com', 'Test', 'Mensaje de prueba desde pgAdmin');
```

---

INSERT INTO "Certificaciones"
("NombreCertificacion","Institucion","FechaObtencion","UrlCredencial","Estado")
VALUES
('Curso ASP.NET Core','UDEMY','2024-03-12','https://ejemplo.com/cert1', TRUE),
('Fundamentos de PostgreSQL','Coursera','2023-11-10',NULL, TRUE);
```

---

SELECT * FROM "Habilidades";
SELECT * FROM "Categorias";
SELECT * FROM "Proyectos";
SELECT * FROM "ContactMessages";
SELECT * FROM "Certificaciones";
```

---
