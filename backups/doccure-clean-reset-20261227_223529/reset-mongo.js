// Local-only clean reset for Doccure's three demo-owned MongoDB collections.
// Existing content is first copied to a separate database on the same Mongo volume.
const backupDatabaseName = "DoccureBackup_20261227_223529";
const targets = [
  { database: "DoccureDb", collection: "Branches" },
  { database: "DoccureDoctorDb", collection: "Doctors" },
  { database: "DoccureDoctorDb", collection: "Reviews" }
];
let copied = 0;
for (const target of targets) {
  const sourceDb = db.getSiblingDB(target.database);
  const source = sourceDb.getCollection(target.collection);
  const count = source.countDocuments({});
  if (count > 0) {
    source.aggregate([{ $match: {} }, { $out: { db: backupDatabaseName, coll: `${target.database}_${target.collection}` } }]);
    copied += count;
  }
  source.deleteMany({});
  print(`${target.database}.${target.collection}: cleared ${count} records`);
}
print(`Mongo logical backup database: ${backupDatabaseName}; copied documents: ${copied}`);
