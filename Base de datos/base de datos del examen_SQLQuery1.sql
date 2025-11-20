
-- crear base de datos 

create database Facturacion 
go
use Facturacion
go

-- crear tablas 
--cliente = id nombre, telefono direccion
--Factura =idfactura, fecha, cajero, monto, idcliente
--DetallFactura == idfacturan, articulo, precioarticulo, cantidad, subtotal

create table Cliente
(
	id int primary key identity(100,100),
	nombre varchar(50) not null,
	telefono varchar(20) null,
	direccion varchar(100)
)

create table Factura
(
	id int identity(1,1),
	fecha datetime default getdate(),
	cajero varchar(50) not null,
	idCliente int,
	constraint FK_IDCLIENTE FOREIGN KEY (idCliente) REFERENCES Cliente(id),
	CONSTRAINT PK_ID PRIMARY KEY (id),
)

--detallFactura = idfacturam, articulo, precioarticulo, cantidad, subtotal

create table DetalleFactura
(
	id int,
	articulo varchar(100),
	precio decimal(12,8) not null default 1,
	cantidad int not null default 1,
	subtotal decimal(12,8) not null default 1,
	CONSTRAINT KF_IDDETALLEFACTURA FOREIGN KEY (id) REFERENCES factura(id)
)




