/*
  Doccure local demo reset.
  Clears business records and application accounts while preserving schema,
  EF migration history, ASP.NET roles, and database configuration.
  Run only from Reset-And-Seed-DemoData.ps1 after a backup.
*/
-- Required SQL Server session options for DELETE operations on tables
-- containing filtered indexes, indexed views or computed-column indexes.
SET ANSI_NULLS ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET QUOTED_IDENTIFIER ON;
SET NUMERIC_ROUNDABORT OFF;

SET NOCOUNT ON;
SET XACT_ABORT ON;
BEGIN TRANSACTION;

/* Identity: clear users, login/session tokens and role assignments; keep roles. */
IF OBJECT_ID(N'DoccureIdentityDb.dbo.AspNetUserTokens', N'U') IS NOT NULL DELETE FROM DoccureIdentityDb.dbo.AspNetUserTokens;
IF OBJECT_ID(N'DoccureIdentityDb.dbo.AspNetUserLogins', N'U') IS NOT NULL DELETE FROM DoccureIdentityDb.dbo.AspNetUserLogins;
IF OBJECT_ID(N'DoccureIdentityDb.dbo.AspNetUserClaims', N'U') IS NOT NULL DELETE FROM DoccureIdentityDb.dbo.AspNetUserClaims;
IF OBJECT_ID(N'DoccureIdentityDb.dbo.AspNetUserRoles', N'U') IS NOT NULL DELETE FROM DoccureIdentityDb.dbo.AspNetUserRoles;
IF OBJECT_ID(N'DoccureIdentityDb.dbo.AspNetUsers', N'U') IS NOT NULL DELETE FROM DoccureIdentityDb.dbo.AspNetUsers;

/* Patient profiles and legacy visit history. */
IF OBJECT_ID(N'DoccurePatientDb.dbo.PatientVisits', N'U') IS NOT NULL DELETE FROM DoccurePatientDb.dbo.PatientVisits;
IF OBJECT_ID(N'DoccurePatientDb.dbo.Patients', N'U') IS NOT NULL DELETE FROM DoccurePatientDb.dbo.Patients;

/* Appointments: remove dependent rows and outbox events before appointments. */
IF OBJECT_ID(N'DoccureAppointmentDb.dbo.OutboxMessages', N'U') IS NOT NULL DELETE FROM DoccureAppointmentDb.dbo.OutboxMessages;
IF OBJECT_ID(N'DoccureAppointmentDb.dbo.DoctorSchedules', N'U') IS NOT NULL DELETE FROM DoccureAppointmentDb.dbo.DoctorSchedules;
IF OBJECT_ID(N'DoccureAppointmentDb.dbo.AppointmentDetails', N'U') IS NOT NULL DELETE FROM DoccureAppointmentDb.dbo.AppointmentDetails;
IF OBJECT_ID(N'DoccureAppointmentDb.dbo.DemoSeedAppointments', N'U') IS NOT NULL DELETE FROM DoccureAppointmentDb.dbo.DemoSeedAppointments;
IF OBJECT_ID(N'DoccureAppointmentDb.dbo.Appointments', N'U') IS NOT NULL DELETE FROM DoccureAppointmentDb.dbo.Appointments;

/* Prescriptions. */
IF OBJECT_ID(N'DoccurePrescriptionDb.dbo.PrescriptionItems', N'U') IS NOT NULL DELETE FROM DoccurePrescriptionDb.dbo.PrescriptionItems;
IF OBJECT_ID(N'DoccurePrescriptionDb.dbo.Prescriptions', N'U') IS NOT NULL DELETE FROM DoccurePrescriptionDb.dbo.Prescriptions;

/* Pharmacy stock and patient shop. */
IF OBJECT_ID(N'PharmacyDb.dbo.Medicines', N'U') IS NOT NULL DELETE FROM PharmacyDb.dbo.Medicines;
IF OBJECT_ID(N'DoccureMarketDb.dbo.Products', N'U') IS NOT NULL DELETE FROM DoccureMarketDb.dbo.Products;

/* Orders and their outbox. */
IF OBJECT_ID(N'DoccureOrderDb.dbo.OrderDetails', N'U') IS NOT NULL DELETE FROM DoccureOrderDb.dbo.OrderDetails;
IF OBJECT_ID(N'DoccureOrderDb.dbo.OutboxMessages', N'U') IS NOT NULL DELETE FROM DoccureOrderDb.dbo.OutboxMessages;
IF OBJECT_ID(N'DoccureOrderDb.dbo.DemoSeedOrders', N'U') IS NOT NULL DELETE FROM DoccureOrderDb.dbo.DemoSeedOrders;
IF OBJECT_ID(N'DoccureOrderDb.dbo.Orders', N'U') IS NOT NULL DELETE FROM DoccureOrderDb.dbo.Orders;

/* Queue service: queue entries and appointment read-model projections. */
IF OBJECT_ID(N'DoccureQueueDb.dbo.DemoSeedQueues', N'U') IS NOT NULL DELETE FROM DoccureQueueDb.dbo.DemoSeedQueues;
IF OBJECT_ID(N'DoccureQueueDb.dbo.ScheduledAppointments', N'U') IS NOT NULL DELETE FROM DoccureQueueDb.dbo.ScheduledAppointments;
IF OBJECT_ID(N'DoccureQueueDb.dbo.PatientQueues', N'U') IS NOT NULL DELETE FROM DoccureQueueDb.dbo.PatientQueues;

/* Search service's relational read model. */
IF OBJECT_ID(N'DoccureSearchDb.dbo.Doctors', N'U') IS NOT NULL DELETE FROM DoccureSearchDb.dbo.Doctors;

/* Reset identity counters for user-facing lists. */
IF OBJECT_ID(N'DoccurePatientDb.dbo.Patients', N'U') IS NOT NULL DBCC CHECKIDENT (N'DoccurePatientDb.dbo.Patients', RESEED, 0) WITH NO_INFOMSGS;
IF OBJECT_ID(N'DoccureAppointmentDb.dbo.Appointments', N'U') IS NOT NULL DBCC CHECKIDENT (N'DoccureAppointmentDb.dbo.Appointments', RESEED, 0) WITH NO_INFOMSGS;
IF OBJECT_ID(N'DoccureAppointmentDb.dbo.AppointmentDetails', N'U') IS NOT NULL DBCC CHECKIDENT (N'DoccureAppointmentDb.dbo.AppointmentDetails', RESEED, 0) WITH NO_INFOMSGS;
IF OBJECT_ID(N'DoccureAppointmentDb.dbo.DoctorSchedules', N'U') IS NOT NULL DBCC CHECKIDENT (N'DoccureAppointmentDb.dbo.DoctorSchedules', RESEED, 0) WITH NO_INFOMSGS;
IF OBJECT_ID(N'DoccurePrescriptionDb.dbo.Prescriptions', N'U') IS NOT NULL DBCC CHECKIDENT (N'DoccurePrescriptionDb.dbo.Prescriptions', RESEED, 0) WITH NO_INFOMSGS;
IF OBJECT_ID(N'DoccurePrescriptionDb.dbo.PrescriptionItems', N'U') IS NOT NULL DBCC CHECKIDENT (N'DoccurePrescriptionDb.dbo.PrescriptionItems', RESEED, 0) WITH NO_INFOMSGS;
IF OBJECT_ID(N'PharmacyDb.dbo.Medicines', N'U') IS NOT NULL DBCC CHECKIDENT (N'PharmacyDb.dbo.Medicines', RESEED, 0) WITH NO_INFOMSGS;
IF OBJECT_ID(N'DoccureMarketDb.dbo.Products', N'U') IS NOT NULL DBCC CHECKIDENT (N'DoccureMarketDb.dbo.Products', RESEED, 0) WITH NO_INFOMSGS;
IF OBJECT_ID(N'DoccureOrderDb.dbo.Orders', N'U') IS NOT NULL DBCC CHECKIDENT (N'DoccureOrderDb.dbo.Orders', RESEED, 0) WITH NO_INFOMSGS;
IF OBJECT_ID(N'DoccureOrderDb.dbo.OrderDetails', N'U') IS NOT NULL DBCC CHECKIDENT (N'DoccureOrderDb.dbo.OrderDetails', RESEED, 0) WITH NO_INFOMSGS;
IF OBJECT_ID(N'DoccureQueueDb.dbo.PatientQueues', N'U') IS NOT NULL DBCC CHECKIDENT (N'DoccureQueueDb.dbo.PatientQueues', RESEED, 0) WITH NO_INFOMSGS;
IF OBJECT_ID(N'DoccureQueueDb.dbo.ScheduledAppointments', N'U') IS NOT NULL DBCC CHECKIDENT (N'DoccureQueueDb.dbo.ScheduledAppointments', RESEED, 0) WITH NO_INFOMSGS;
IF OBJECT_ID(N'DoccureSearchDb.dbo.Doctors', N'U') IS NOT NULL DBCC CHECKIDENT (N'DoccureSearchDb.dbo.Doctors', RESEED, 0) WITH NO_INFOMSGS;

COMMIT TRANSACTION;
PRINT 'Doccure SQL business data reset completed. Schemas, migration history and Identity roles were preserved.';
