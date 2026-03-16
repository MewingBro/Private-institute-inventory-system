create database jimenez
use jimenez
drop database jimenez

create table software(
Snlicencia varchar(50) primary key, 
Drivers varchar(1000),
Programasinstalados varchar(1000),
Observacionessoftware varchar(1000)
)
create table dispositivos(
Serialnumber varchar(50) primary key,
Dispositivo varchar(50),
Marca varchar(30),
Estado varchar(15),
Capacidad varchar(30),
Modelo varchar(30),
Version_ varchar(15),
Observaciones varchar(1000)

)

create table computadoras(
Nummaquina varchar(20) primary key,
Serialnumber1 varchar(50) foreign key references dispositivos (Serialnumber),
Snlicencia1 varchar(50) foreign key references software (Snlicencia)
)
select Nummaquinalab3, Snlicencialab3, Driverslab3, Programasinstaladoslab3, Observacionessoftwarelab3, Serialnumberlab3, Dispositivolab3, Marcalab3, Estadolab3, Capacidadlab3, Modelolab3, Versionlab3, Observacioneslab3 from computadoraslab3
inner join softwarelab3 
on computadoraslab3.Snlicencia1lab3 = softwarelab3.Snlicencialab3
inner join dispositivoslab3
on computadoraslab3.Serialnumber1lab3 = dispositivoslab3.Serialnumberlab3


create table mobiliario(
Placamueble varchar(30) primary key,
Nombremueble varchar(20),
Colormueble varchar(15),
Estadomueble varchar(20),
Observacionesmueble varchar(1000)
)

create table usuarios(
nombre varchar(450) primary key,
contraseña varchar(20)
)


create table laboratorios(
Numerolaboratorio varchar(10) primary key, 
nombre1 varchar(450) foreign key references usuarios (nombre),
placamueble1 varchar(30) foreign key references mobiliario (Placamueble),
Nummaquina1 varchar(20) foreign key references computadoras (Nummaquina)
)

drop database jimenez


insert into usuarios values ('Admin',12345)



create table softwarelab2(
Snlicencialab2 varchar(50) primary key, 
Driverslab2 varchar(1000),
Programasinstaladoslab2 varchar(1000),
Observacionessoftwarelab2 varchar(1000)
)
create table dispositivoslab2(
Serialnumberlab2 varchar(50) primary key,
Dispositivolab2 varchar(50),
Marcalab2 varchar(30),
Estadolab2 varchar(15),
Capacidadlab2 varchar(30),
Modelolab2 varchar(30),
Versionlab2 varchar(15),
Observacioneslab2 varchar(1000)

)

create table computadoraslab2(
Nummaquinalab2 varchar(20) primary key,
Serialnumber1lab2 varchar(50) foreign key references dispositivoslab2 (serialnumberlab2),
Snlicencia1lab2 varchar(50) foreign key references softwarelab2 (snlicencialab2)
)
select * from computadoras, software, dispositivos

create table mobiliariolab2(
Placamueblelab2 varchar(30) primary key,
Nombremueblelab2 varchar(20),
Colormueblelab2 varchar(15),
Estadomueblelab2 varchar(20),
Observacionesmueblelab2 varchar(1000)
)



create table laboratorioslab2(
Numerolaboratoriolab2 varchar(10) primary key, 
Placamueble1lab2 varchar(30) foreign key references mobiliariolab2 (placamueblelab2),
Nummaquina1lab2 varchar(20) foreign key references computadoraslab2 (nummaquinalab2)
)

create table softwarelab3(
Snlicencialab3 varchar(50) primary key, 
Driverslab3 varchar(1000),
Programasinstaladoslab3 varchar(1000),
Observacionessoftwarelab3 varchar(1000)
)
create table dispositivoslab3(
Serialnumberlab3 varchar(50) primary key,
Dispositivolab3 varchar(50),
Marcalab3 varchar(30),
Estadolab3 varchar(15),
Capacidadlab3 varchar(30),
Modelolab3 varchar(30),
Versionlab3 varchar(15),
Observacioneslab3 varchar(1000)

)

create table computadoraslab3(
Nummaquinalab3 varchar(20) primary key,
Serialnumber1lab3 varchar(50) foreign key references dispositivoslab3 (Serialnumberlab3),
Snlicencia1lab3 varchar(50) foreign key references softwarelab3 (Snlicencialab3)
)
select * from computadoras, software, dispositivos

create table mobiliariolab3(
Placamueblelab3 varchar(30) primary key,
Nombremueblelab3 varchar(20),
Colormueblelab3 varchar(15),
Estadomueblelab3 varchar(20),
Observacionesmueblelab3 varchar(1000)
)



create table laboratorioslab3(
Numerolaboratoriolab3 varchar(10) primary key, 
Placamueble1lab3 varchar(30) foreign key references mobiliariolab3 (Placamueblelab3),
Nummaquina1lab3 varchar(20) foreign key references computadoraslab3 (Nummaquinalab3)
)















 





