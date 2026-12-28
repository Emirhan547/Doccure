/* Fails the reset-and-seed script if a required dataset is missing or incomplete. */
SET NOCOUNT ON;

IF (SELECT COUNT(*) FROM DoccureIdentityDb.dbo.AspNetUsers) < 31
    THROW 51101, 'Expected admin + 15 doctor + 15 patient Identity users.', 1;
IF (SELECT COUNT(*) FROM DoccurePatientDb.dbo.Patients) < 15
    THROW 51102, 'Expected at least 15 patient profiles.', 1;
IF (SELECT COUNT(*) FROM DoccureAppointmentDb.dbo.DemoSeedAppointments) < 45
    THROW 51103, 'Expected 45 seeded appointments.', 1;
IF (SELECT COUNT(*) FROM DoccureAppointmentDb.dbo.AppointmentDetails) < 45
    THROW 51104, 'Expected 45 appointment detail records.', 1;
IF (SELECT COUNT(*) FROM DoccureAppointmentDb.dbo.DoctorSchedules) < 500
    THROW 51105, 'Expected at least 500 doctor schedule slots.', 1;
IF (SELECT COUNT(*) FROM DoccurePatientDb.dbo.PatientVisits) < 15
    THROW 51106, 'Expected at least 15 patient visit history records.', 1;
IF (SELECT COUNT(*) FROM DoccurePrescriptionDb.dbo.Prescriptions) < 15
    THROW 51107, 'Expected at least 15 prescription records.', 1;
IF (SELECT COUNT(*) FROM DoccurePrescriptionDb.dbo.PrescriptionItems) < 30
    THROW 51108, 'Expected at least 30 prescription items.', 1;
IF (SELECT COUNT(*) FROM PharmacyDb.dbo.Medicines) < 20
    THROW 51109, 'Expected 20 pharmacy medicine records.', 1;
IF (SELECT COUNT(*) FROM DoccureMarketDb.dbo.Products) < 20
    THROW 51110, 'Expected 20 market product records.', 1;
IF (SELECT COUNT(*) FROM DoccureOrderDb.dbo.DemoSeedOrders) < 15
    THROW 51111, 'Expected 15 seeded orders.', 1;
IF (SELECT COUNT(*) FROM DoccureOrderDb.dbo.OrderDetails) < 30
    THROW 51112, 'Expected at least 30 order detail records.', 1;
IF (SELECT COUNT(*) FROM DoccureQueueDb.dbo.DemoSeedQueues) < 15
    THROW 51113, 'Expected 15 patient queue records.', 1;
IF (SELECT COUNT(*) FROM DoccureQueueDb.dbo.ScheduledAppointments) < 45
    THROW 51114, 'Expected 45 scheduled appointment projections.', 1;
IF (SELECT COUNT(*) FROM DoccureSearchDb.dbo.Doctors) < 15
    THROW 51115, 'Expected 15 SQL search doctor records.', 1;

SELECT N'Identity users' AS Dataset, COUNT(*) AS Total FROM DoccureIdentityDb.dbo.AspNetUsers
UNION ALL SELECT N'Patient profiles', COUNT(*) FROM DoccurePatientDb.dbo.Patients
UNION ALL SELECT N'Appointments', COUNT(*) FROM DoccureAppointmentDb.dbo.DemoSeedAppointments
UNION ALL SELECT N'Appointment details', COUNT(*) FROM DoccureAppointmentDb.dbo.AppointmentDetails
UNION ALL SELECT N'Doctor schedule rows', COUNT(*) FROM DoccureAppointmentDb.dbo.DoctorSchedules
UNION ALL SELECT N'Patient visits', COUNT(*) FROM DoccurePatientDb.dbo.PatientVisits
UNION ALL SELECT N'Prescriptions', COUNT(*) FROM DoccurePrescriptionDb.dbo.Prescriptions
UNION ALL SELECT N'Prescription items', COUNT(*) FROM DoccurePrescriptionDb.dbo.PrescriptionItems
UNION ALL SELECT N'Pharmacy medicines', COUNT(*) FROM PharmacyDb.dbo.Medicines
UNION ALL SELECT N'Market products', COUNT(*) FROM DoccureMarketDb.dbo.Products
UNION ALL SELECT N'Orders', COUNT(*) FROM DoccureOrderDb.dbo.DemoSeedOrders
UNION ALL SELECT N'Order details', COUNT(*) FROM DoccureOrderDb.dbo.OrderDetails
UNION ALL SELECT N'Patient queue entries', COUNT(*) FROM DoccureQueueDb.dbo.DemoSeedQueues
UNION ALL SELECT N'Scheduled appointment projections', COUNT(*) FROM DoccureQueueDb.dbo.ScheduledAppointments
UNION ALL SELECT N'Search doctors', COUNT(*) FROM DoccureSearchDb.dbo.Doctors;
