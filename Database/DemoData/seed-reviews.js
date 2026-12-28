// Fictional patient feedback for the local Doccure dataset.
// Fixed ObjectIds plus $setOnInsert make this script safe to run repeatedly.
const database = db.getSiblingDB("DoccureDoctorDb");
const reviews = database.getCollection("Reviews");

const patientIds = {
  elif: "a1000000-0000-4000-8000-000000000001",
  burak: "a1000000-0000-4000-8000-000000000002",
  zeynep: "a1000000-0000-4000-8000-000000000003",
  cemre: "a1000000-0000-4000-8000-000000000004",
  deniz: "a1000000-0000-4000-8000-000000000005",
  mehmet: "a1000000-0000-4000-8000-000000000006",
  selin: "a1000000-0000-4000-8000-000000000007",
  ece: "a1000000-0000-4000-8000-000000000008",
  onur: "a1000000-0000-4000-8000-000000000009",
  derya: "a1000000-0000-4000-8000-000000000010",
  kerem: "a1000000-0000-4000-8000-000000000011",
  asli: "a1000000-0000-4000-8000-000000000012",
  nilay: "a1000000-0000-4000-8000-000000000013",
  oguzhan: "a1000000-0000-4000-8000-000000000014",
  merve: "a1000000-0000-4000-8000-000000000015"
};

const patientImages = [
  "patient1.jpg", "patient2.jpg", "patient3.jpg", "patient4.jpg", "patient5.jpg",
  "patient6.jpg", "patient7.jpg", "patient8.jpg", "patient9.jpg", "patient10.jpg"
];
const patientImage = (file) => `/doccure-doctor-appointment-booking-bootstrap-template-admin-dashboard/assets/img/patients/${file}`;
const now = Date.now();
const day = 24 * 60 * 60 * 1000;

const data = [
  ["76c000000000000000000001", "65B000000000000000000001", "elif", "Elif Karaca", "Muayene sırasında süreç açık ve anlaşılır şekilde aktarıldı. Kontrol planı hakkında bilgilendirildim.", 5, true, 34],
  ["76c000000000000000000002", "65B000000000000000000001", "deniz", "Deniz Arslan", "Randevu saatinde kabul edildim. Sorularım dikkatle dinlendi.", 5, true, 19],
  ["76c000000000000000000003", "65B000000000000000000002", "burak", "Burak Aydın", "Muayene düzenli ilerledi, yapılacak takip konusunda bilgi aldım.", 5, true, 27],
  ["76c000000000000000000004", "65B000000000000000000002", "kerem", "Kerem Polat", "Bekleme süresi makuldü. İletişim ve bilgilendirmeden memnun kaldım.", 4, true, 16],
  ["76c000000000000000000005", "65B000000000000000000003", "zeynep", "Zeynep Yıldız", "Çocuğumuzun kontrolü sırasında tüm aşamalar sakin ve açıklayıcı biçimde anlatıldı.", 5, true, 31],
  ["76c000000000000000000006", "65B000000000000000000003", "asli", "Aslı Çetin", "Gelişim takibiyle ilgili sorularımıza ayrıntılı yanıt aldık.", 5, true, 21],
  ["76c000000000000000000007", "65B000000000000000000004", "cemre", "Cemre Aksoy", "Cilt şikâyetlerim dinlendi ve kontrol süreci net biçimde açıklandı.", 5, true, 42],
  ["76c000000000000000000008", "65B000000000000000000004", "burak", "Burak Aydın", "Daha önceki kontrollerime göre sürecin takibi kolaylaştı.", 4, true, 25],
  ["76c000000000000000000009", "65B000000000000000000004", "asli", "Aslı Çetin", "Kullanılan ürünler ve cilt bakım rutini hakkında bilgilendirme yapıldı.", 5, true, 12],
  ["76c000000000000000000010", "65B000000000000000000005", "onur", "Onur Şahin", "Şikâyetlerim ve günlük yaşam düzenim birlikte değerlendirildi.", 5, true, 29],
  ["76c000000000000000000011", "65B000000000000000000005", "mehmet", "Mehmet Yalçın", "Kontrol randevusunda önceki ölçümler üzerinden ilerlenmesi faydalı oldu.", 4, true, 17],
  ["76c000000000000000000012", "65B000000000000000000006", "kerem", "Kerem Polat", "Hareket kısıtlılığıyla ilgili sorularım yanıtlandı, takip önerileri netti.", 5, true, 22],
  ["76c000000000000000000013", "65B000000000000000000006", "cemre", "Cemre Aksoy", "Muayene ve bilgilendirme süreci düzenliydi.", 4, true, 14],
  ["76c000000000000000000014", "65B000000000000000000007", "asli", "Aslı Çetin", "Cilt hassasiyeti konusunda anlaşılır öneriler aldım.", 5, true, 18],
  ["76c000000000000000000015", "65B000000000000000000007", "ece", "Ece Demir", "İlk muayenemdi. Süreç hakkında bilgilendirilmek kendimi rahat hissettirdi.", 5, true, 9],
  ["76c000000000000000000016", "65B000000000000000000008", "derya", "Derya Kurt", "Göz muayenesi sırasında yapılan açıklamalar oldukça anlaşılırdı.", 5, true, 11],
  ["76c000000000000000000017", "65B000000000000000000008", "selin", "Selin Koç", "Kontrol süreci hızlı ve düzenliydi.", 4, true, 23],
  ["76c000000000000000000018", "65B000000000000000000009", "cemre", "Cemre Aksoy", "Rutin kontrolümde tüm sorularımı rahatça sorabildim.", 5, true, 36],
  ["76c000000000000000000019", "65B000000000000000000009", "merve", "Merve Güneş", "Bilgilendirme ve randevu koordinasyonu başarılıydı.", 5, true, 13],
  ["76c000000000000000000020", "65B000000000000000000010", "mehmet", "Mehmet Yalçın", "Kontrol sonuçlarının önceki kayıtlarla birlikte değerlendirilmesi faydalı oldu.", 5, true, 32],
  ["76c000000000000000000021", "65B000000000000000000010", "oguzhan", "Oğuzhan Kaya", "Muayene süreci planlıydı. Takip adımları net şekilde anlatıldı.", 4, true, 15],
  ["76c000000000000000000022", "65B000000000000000000004", "nilay", "Nilay Ergin", "Randevu ve kontrol sürecinde iletişimden memnun kaldım.", 5, true, 7],
  ["76c000000000000000000023", "65B000000000000000000001", "merve", "Merve Güneş", "Sorularımın yanıtlanması ve takip planının açıklanması güzeldi.", 4, true, 5],
  ["76c000000000000000000024", "65B000000000000000000006", "deniz", "Deniz Arslan", "Kontrol sırasında hareket kabiliyeti ve günlük aktiviteler üzerinde duruldu.", 5, true, 20],
  ["76c000000000000000000025", "65B000000000000000000011", "merve", "Merve Güneş", "Yıllık kontrolümde önceki sonuçlarım da dikkate alındı. Görüşme düzenli ve bilgilendiriciydi.", 5, true, 8],
  ["76c000000000000000000026", "65B000000000000000000012", "oguzhan", "Oğuzhan Kaya", "Şikâyetlerimi ayrıntılı anlatabildim. Tetkik ve takip adımları açıklandı.", 4, true, 11],
  ["76c000000000000000000027", "65B000000000000000000013", "asli", "Aslı Çetin", "Kontrol sonuçları anlaşılır şekilde değerlendirildi ve sonraki randevu planım netleşti.", 5, true, 6],
  ["76c000000000000000000028", "65B000000000000000000014", "kerem", "Kerem Polat", "Muayenede günlük hareketlerim ve spor alışkanlıklarım dikkate alındı.", 5, true, 9],
  ["76c000000000000000000029", "65B000000000000000000015", "nilay", "Nilay Ergin", "Baş ağrılarımın ne zaman arttığını konuşup takip için uygulanabilir bir plan oluşturduk.", 4, true, 14],
  ["76c000000000000000000030", "65B000000000000000000001", "cemre", "Cemre Aksoy", "Muayene boyunca sorularım yanıtlandı. Kontrol süreci ve ölçümler hakkında bilgilendirildim.", 5, true, 4]
];

let inserted = 0;
for (let index = 0; index < data.length; index++) {
  const [id, doctorId, patientKey, userName, comment, rating, recommend, daysAgo] = data[index];
  const imageFile = patientImages[index % patientImages.length];
  const review = {
    _id: ObjectId(id),
    DoctorId: doctorId,
    UserId: patientIds[patientKey],
    UserName: userName,
    UserImageUrl: patientImage(imageFile),
    Comment: comment,
    Rating: rating,
    Recommend: recommend,
    LikeCount: (index * 3 + 2) % 19,
    CreatedDate: new Date(now - daysAgo * day),
    Status: true
  };
  const result = reviews.updateOne({ _id: review._id }, { $setOnInsert: review }, { upsert: true });
  if (result.upsertedCount === 1) inserted++;
}

print(`Demo review seed completed. Inserted: ${inserted}; existing preserved: ${data.length - inserted}.`);
