// Actual counts after reset-and-seed.
const targets = [
  ["DoccureDb", "Branches", 10],
  ["DoccureDoctorDb", "Doctors", 15],
  ["DoccureDoctorDb", "Reviews", 30]
];
let failed = false;
for (const [databaseName, collectionName, expected] of targets) {
  const actual = db.getSiblingDB(databaseName).getCollection(collectionName).countDocuments({});
  print(`${databaseName}.${collectionName}: ${actual} (expected ${expected})`);
  if (actual < expected) failed = true;
}
if (failed) throw new Error("MongoDB demo dataset verification failed.");
