-- ============================================================
-- bwt_sistemas_gestion - Script de creación de base de datos
-- Servidor: 10.0.0.6
-- Fecha: 2026-03
-- ============================================================

USE master;
GO

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'bwt_sistemas_gestion')
BEGIN
    CREATE DATABASE bwt_sistemas_gestion;
END
GO

USE bwt_sistemas_gestion;
GO

-- ── Empresas ──────────────────────────────────────────────────────────────────
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Empresas')
BEGIN
    CREATE TABLE Empresas (
        Id          INT IDENTITY(1,1) PRIMARY KEY,
        Nombre      NVARCHAR(100) NOT NULL,
        RazonSocial NVARCHAR(200) NULL,
        Activo      BIT NOT NULL DEFAULT 1
    );
END
GO

-- ── Ubicaciones ───────────────────────────────────────────────────────────────
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Ubicaciones')
BEGIN
    CREATE TABLE Ubicaciones (
        Id        INT IDENTITY(1,1) PRIMARY KEY,
        Nombre    NVARCHAR(100) NOT NULL,
        EmpresaId INT NOT NULL,
        Activo    BIT NOT NULL DEFAULT 1,
        CONSTRAINT FK_Ubicaciones_Empresas FOREIGN KEY (EmpresaId)
            REFERENCES Empresas(Id) ON DELETE NO ACTION
    );
END
GO

-- ── Proveedores ───────────────────────────────────────────────────────────────
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Proveedores')
BEGIN
    CREATE TABLE Proveedores (
        Id       INT IDENTITY(1,1) PRIMARY KEY,
        Nombre   NVARCHAR(200) NOT NULL,
        Contacto NVARCHAR(200) NULL,
        Telefono NVARCHAR(50)  NULL,
        Email    NVARCHAR(200) NULL,
        Activo   BIT NOT NULL DEFAULT 1
    );
END
GO

-- ── TiposSoftware ─────────────────────────────────────────────────────────────
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'TiposSoftware')
BEGIN
    CREATE TABLE TiposSoftware (
        Id     INT IDENTITY(1,1) PRIMARY KEY,
        Nombre NVARCHAR(100) NOT NULL,
        Activo BIT NOT NULL DEFAULT 1
    );
END
GO

-- ── Equipos ───────────────────────────────────────────────────────────────────
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Equipos')
BEGIN
    CREATE TABLE Equipos (
        Id               INT IDENTITY(1,1) PRIMARY KEY,
        Nombre           NVARCHAR(50)  NOT NULL,
        EtiquetaInterna  NVARCHAR(50)  NULL,
        Usuario1         NVARCHAR(200) NOT NULL,
        Usuario2         NVARCHAR(200) NULL,
        UbicacionId      INT NOT NULL,
        EmpresaId        INT NOT NULL,
        Marca            NVARCHAR(100) NULL,
        Modelo           NVARCHAR(100) NULL,
        NumeroSerie      NVARCHAR(100) NULL,
        MacWifi          NVARCHAR(50)  NULL,
        Procesador       NVARCHAR(100) NULL,
        Ram              NVARCHAR(50)  NULL,
        Disco            NVARCHAR(100) NULL,
        BackupAzure      BIT NOT NULL DEFAULT 0,
        ProveedorId      INT NULL,
        FechaCompra      DATETIME NULL,
        Observaciones    NVARCHAR(MAX) NULL,
        FechaCreacion    DATETIME NOT NULL DEFAULT GETDATE(),
        FechaModificacion DATETIME NOT NULL DEFAULT GETDATE(),
        CONSTRAINT FK_Equipos_Ubicaciones FOREIGN KEY (UbicacionId)
            REFERENCES Ubicaciones(Id) ON DELETE NO ACTION,
        CONSTRAINT FK_Equipos_Empresas FOREIGN KEY (EmpresaId)
            REFERENCES Empresas(Id) ON DELETE NO ACTION,
        CONSTRAINT FK_Equipos_Proveedores FOREIGN KEY (ProveedorId)
            REFERENCES Proveedores(Id) ON DELETE SET NULL
    );
END
GO

-- ── Impresoras ────────────────────────────────────────────────────────────────
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Impresoras')
BEGIN
    CREATE TABLE Impresoras (
        Id               INT IDENTITY(1,1) PRIMARY KEY,
        Nombre           NVARCHAR(100) NOT NULL,
        Marca            NVARCHAR(100) NULL,
        Modelo           NVARCHAR(100) NULL,
        Ip               NVARCHAR(50)  NULL,
        Mac              NVARCHAR(50)  NULL,
        TonerCompatible  NVARCHAR(200) NULL,
        UbicacionId      INT NOT NULL,
        EmpresaId        INT NOT NULL,
        UsuarioWeb       NVARCHAR(100) NULL,
        PasswordWeb      NVARCHAR(100) NULL,
        FechaCreacion    DATETIME NOT NULL DEFAULT GETDATE(),
        FechaModificacion DATETIME NOT NULL DEFAULT GETDATE(),
        CONSTRAINT FK_Impresoras_Ubicaciones FOREIGN KEY (UbicacionId)
            REFERENCES Ubicaciones(Id) ON DELETE NO ACTION,
        CONSTRAINT FK_Impresoras_Empresas FOREIGN KEY (EmpresaId)
            REFERENCES Empresas(Id) ON DELETE NO ACTION
    );
END
GO

-- ── Servidores ────────────────────────────────────────────────────────────────
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Servidores')
BEGIN
    CREATE TABLE Servidores (
        Id               INT IDENTITY(1,1) PRIMARY KEY,
        Nombre           NVARCHAR(100) NOT NULL,
        Ip               NVARCHAR(50)  NOT NULL,
        Funcion          NVARCHAR(100) NOT NULL,
        UbicacionId      INT NOT NULL,
        EmpresaId        INT NOT NULL,
        SistemaOperativo NVARCHAR(100) NULL,
        Procesador       NVARCHAR(100) NULL,
        Ram              NVARCHAR(50)  NULL,
        Disco            NVARCHAR(100) NULL,
        Observaciones    NVARCHAR(MAX) NULL,
        FechaCreacion    DATETIME NOT NULL DEFAULT GETDATE(),
        FechaModificacion DATETIME NOT NULL DEFAULT GETDATE(),
        CONSTRAINT FK_Servidores_Ubicaciones FOREIGN KEY (UbicacionId)
            REFERENCES Ubicaciones(Id) ON DELETE NO ACTION,
        CONSTRAINT FK_Servidores_Empresas FOREIGN KEY (EmpresaId)
            REFERENCES Empresas(Id) ON DELETE NO ACTION
    );
END
GO

-- ── Licencias ─────────────────────────────────────────────────────────────────
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Licencias')
BEGIN
    CREATE TABLE Licencias (
        Id               INT IDENTITY(1,1) PRIMARY KEY,
        PedidoNumero     NVARCHAR(100) NULL,
        ProveedorId      INT NULL,
        EmpresaId        INT NOT NULL,
        FechaCompra      DATETIME NOT NULL,
        FechaAsignacion  DATETIME NULL,
        TipoSoftwareId   INT NOT NULL,
        Version          NVARCHAR(100) NULL,
        ClaveSerial      NVARCHAR(500) NOT NULL,
        TipoLicencia     NVARCHAR(20)  NOT NULL DEFAULT 'Perpetua',  -- Perpetua / Temporal
        FechaVencimiento DATETIME NULL,
        Estado           NVARCHAR(20)  NOT NULL DEFAULT 'Libre',      -- Libre / Reservada / Asignada
        ReservadaPara    NVARCHAR(200) NULL,
        EquipoId         INT NULL,
        FechaCreacion    DATETIME NOT NULL DEFAULT GETDATE(),
        FechaModificacion DATETIME NOT NULL DEFAULT GETDATE(),
        CONSTRAINT FK_Licencias_Proveedores FOREIGN KEY (ProveedorId)
            REFERENCES Proveedores(Id) ON DELETE SET NULL,
        CONSTRAINT FK_Licencias_Empresas FOREIGN KEY (EmpresaId)
            REFERENCES Empresas(Id) ON DELETE NO ACTION,
        CONSTRAINT FK_Licencias_TiposSoftware FOREIGN KEY (TipoSoftwareId)
            REFERENCES TiposSoftware(Id) ON DELETE NO ACTION,
        CONSTRAINT FK_Licencias_Equipos FOREIGN KEY (EquipoId)
            REFERENCES Equipos(Id) ON DELETE SET NULL,
        CONSTRAINT CHK_Licencias_TipoLicencia CHECK (TipoLicencia IN ('Perpetua', 'Temporal')),
        CONSTRAINT CHK_Licencias_Estado CHECK (Estado IN ('Libre', 'Reservada', 'Asignada'))
    );
END
GO

-- ── EquipoLicencias ───────────────────────────────────────────────────────────
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'EquipoLicencias')
BEGIN
    CREATE TABLE EquipoLicencias (
        Id                  INT IDENTITY(1,1) PRIMARY KEY,
        EquipoId            INT NOT NULL,
        LicenciaId          INT NOT NULL,
        FechaAsignacion     DATETIME NOT NULL DEFAULT GETDATE(),
        FechaDesasignacion  DATETIME NULL,
        Activo              BIT NOT NULL DEFAULT 1,
        CONSTRAINT FK_EquipoLicencias_Equipos FOREIGN KEY (EquipoId)
            REFERENCES Equipos(Id) ON DELETE CASCADE,
        CONSTRAINT FK_EquipoLicencias_Licencias FOREIGN KEY (LicenciaId)
            REFERENCES Licencias(Id) ON DELETE CASCADE
    );

    -- Una licencia no puede estar activa en más de un equipo simultáneamente
    CREATE UNIQUE INDEX UQ_EquipoLicencia_LicenciaActiva
        ON EquipoLicencias (LicenciaId)
        WHERE Activo = 1;
END
GO

-- ── Datos iniciales (seed) ────────────────────────────────────────────────────
IF NOT EXISTS (SELECT * FROM Empresas)
BEGIN
    INSERT INTO Empresas (Nombre, RazonSocial, Activo) VALUES
        ('BWT',      'BWT S.A.',      1),
        ('Andemira',  'Andemira S.A.', 1);
END
GO

IF NOT EXISTS (SELECT * FROM Ubicaciones)
BEGIN
    -- BWT (Id=1)
    INSERT INTO Ubicaciones (Nombre, EmpresaId, Activo) VALUES
        ('Buenos Aires',        1, 1),
        ('Comodoro Rivadavia',  1, 1),
        ('Tres Picos',          1, 1);
    -- Andemira (Id=2)
    INSERT INTO Ubicaciones (Nombre, EmpresaId, Activo) VALUES
        ('Buenos Aires',        2, 1);
END
GO

IF NOT EXISTS (SELECT * FROM TiposSoftware)
BEGIN
    INSERT INTO TiposSoftware (Nombre, Activo) VALUES
        ('Windows',  1),
        ('Office',   1),
        ('AutoCAD',  1),
        ('Project',  1),
        ('Antivirus',1),
        ('Adobe',    1);
END
GO

PRINT 'Base de datos bwt_sistemas_gestion creada exitosamente.';
GO
