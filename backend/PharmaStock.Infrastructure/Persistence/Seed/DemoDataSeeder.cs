using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PharmaStock.Domain.Inventory;
using PharmaStock.Domain.Medicines;
using PharmaStock.Domain.Supplies;

namespace PharmaStock.Infrastructure.Persistence.Seed;

/// <summary>
/// Sample medicines, suppliers, deliveries and dispensing history for development, written as
/// ordinary rows so every screen and report reads them from the database like real data.
/// Dates are relative to today, so the data always contains one expired batch, two batches
/// that expire soon and a few low-stock medicines. Enabled with Seed:DemoData.
/// </summary>
internal static class DemoDataSeeder
{
    private const string SeedUser = "demo-seed";

    public static async Task SeedAsync(AppDbContext db, ILogger logger)
    {
        if (await db.Set<Medicine>().AnyAsync())
            return;

        var categories = await db.Set<Category>().ToDictionaryAsync(c => c.Name);
        var today = DateOnly.FromDateTime(DateTime.Now);
        var now = DateTime.UtcNow;

        Medicine Med(string name, string ingredient, string strength, DosageForm form, string category,
            string manufacturer, string barcode, decimal price, bool prescription) => new()
        {
            Name = name,
            ActiveIngredient = ingredient,
            Strength = strength,
            DosageForm = form,
            CategoryId = categories[category].Id,
            Manufacturer = manufacturer,
            Barcode = barcode,
            UnitPrice = price,
            RequiresPrescription = prescription
        };

        var paracetamol = Med("Paracetamol", "Paracetamol", "500 mg", DosageForm.Tablet, "Analgesics", "Northfield Generics", "3800100000011", 2.50m, false);
        var ibuprofen = Med("Ibuprofen", "Ibuprofen", "400 mg", DosageForm.Tablet, "Analgesics", "Northfield Generics", "3800100000028", 3.20m, false);
        var amoxicillin = Med("Amoxicillin", "Amoxicillin trihydrate", "500 mg", DosageForm.Capsule, "Antibiotics", "Vela Pharmaceuticals", "3800100000035", 6.90m, true);
        var azithromycin = Med("Azithromycin", "Azithromycin dihydrate", "250 mg", DosageForm.Tablet, "Antibiotics", "Vela Pharmaceuticals", "3800100000042", 11.40m, true);
        var amlodipine = Med("Amlodipine", "Amlodipine besylate", "5 mg", DosageForm.Tablet, "Cardiovascular", "Corvia Labs", "3800100000059", 4.80m, true);
        var atorvastatin = Med("Atorvastatin", "Atorvastatin calcium", "20 mg", DosageForm.Tablet, "Cardiovascular", "Corvia Labs", "3800100000066", 7.60m, true);
        var salbutamol = Med("Salbutamol", "Salbutamol sulfate", "100 mcg/dose", DosageForm.Inhaler, "Respiratory", "Airwell Health", "3800100000073", 9.90m, true);
        var cetirizine = Med("Cetirizine", "Cetirizine dihydrochloride", "10 mg", DosageForm.Tablet, "Respiratory", "Airwell Health", "3800100000080", 2.90m, false);
        var omeprazole = Med("Omeprazole", "Omeprazole", "20 mg", DosageForm.Capsule, "Gastrointestinal", "Northfield Generics", "3800100000097", 4.10m, false);
        var metformin = Med("Metformin", "Metformin hydrochloride", "850 mg", DosageForm.Tablet, "Antidiabetics", "Corvia Labs", "3800100000103", 3.70m, true);
        var vitaminD = Med("Vitamin D3", "Cholecalciferol", "1000 IU", DosageForm.Capsule, "Vitamins & Supplements", "Solaris Nutrition", "3800100000110", 5.50m, false);
        var hydrocortisone = Med("Hydrocortisone", "Hydrocortisone acetate", "1%", DosageForm.Cream, "Dermatology", "Dermacare", "3800100000127", 4.40m, false);

        Medicine[] medicines = [paracetamol, ibuprofen, amoxicillin, azithromycin, amlodipine, atorvastatin, salbutamol, cetirizine, omeprazole, metformin, vitaminD, hydrocortisone];
        db.Set<Medicine>().AddRange(medicines);

        var medSupply = new Supplier { Name = "MedSupply Distribution", ContactPerson = "Ana Petrova", Email = "orders@medsupply.example", Phone = "+359 2 555 0101", Address = "12 Industrial Zone, Sofia" };
        var pharmaLink = new Supplier { Name = "PharmaLink Wholesale", ContactPerson = "Marco Rossi", Email = "sales@pharmalink.example", Phone = "+359 2 555 0202", Address = "48 Logistics Park, Plovdiv" };
        var healthLogistics = new Supplier { Name = "HealthCare Logistics", ContactPerson = "Elena Georgieva", Email = "service@hclogistics.example", Phone = "+359 52 555 0303", Address = "7 Port Road, Varna" };
        db.Set<Supplier>().AddRange(medSupply, pharmaLink, healthLogistics);

        await db.SaveChangesAsync();

        (Medicine Medicine, int Minimum, string Location)[] settings =
        [
            (paracetamol, 50, "A1"), (ibuprofen, 40, "A1"), (amoxicillin, 30, "B2"), (azithromycin, 10, "B2"),
            (amlodipine, 30, "C1"), (atorvastatin, 30, "C1"), (salbutamol, 20, "D3"), (cetirizine, 25, "D1"),
            (omeprazole, 30, "E1"), (metformin, 40, "F1"), (vitaminD, 20, "G1"), (hydrocortisone, 5, "H2")
        ];
        db.Set<InventoryItem>().AddRange(settings.Select(s => new InventoryItem
        {
            MedicineId = s.Medicine.Id,
            MinimumStockLevel = s.Minimum,
            StorageLocation = $"Shelf {s.Location}"
        }));

        var batches = new Dictionary<Medicine, Batch>();

        async Task ReceivedSupplyAsync(Supplier supplier, int daysAgo, params (Medicine Medicine, int Quantity, decimal Cost, string Batch, int ExpiresInDays)[] lines)
        {
            var received = now.AddDays(-daysAgo);
            var supply = new Supply
            {
                ReferenceNumber = $"SUP-{received.AddDays(-4):yyyyMMdd}-001",
                SupplierId = supplier.Id,
                Status = SupplyStatus.Received,
                OrderDate = received.AddDays(-4),
                ExpectedDeliveryDate = DateOnly.FromDateTime(received),
                ReceivedDate = received,
                CreatedBy = SeedUser,
                ReceivedBy = SeedUser,
                Items = lines.Select(l => new SupplyItem
                {
                    MedicineId = l.Medicine.Id,
                    OrderedQuantity = l.Quantity,
                    ReceivedQuantity = l.Quantity,
                    UnitCost = l.Cost,
                    BatchNumber = l.Batch,
                    ExpirationDate = today.AddDays(l.ExpiresInDays)
                }).ToList()
            };
            db.Set<Supply>().Add(supply);
            await db.SaveChangesAsync();

            foreach (var item in supply.Items)
            {
                var medicine = lines.First(l => l.Medicine.Id == item.MedicineId).Medicine;
                var batch = new Batch
                {
                    MedicineId = item.MedicineId,
                    BatchNumber = item.BatchNumber!,
                    ExpirationDate = item.ExpirationDate!.Value,
                    QuantityReceived = item.OrderedQuantity,
                    QuantityOnHand = item.OrderedQuantity,
                    UnitCost = item.UnitCost,
                    ReceivedDate = received,
                    SupplyItemId = item.Id
                };
                batches[medicine] = batch;
                db.Set<StockMovement>().Add(new StockMovement
                {
                    MedicineId = item.MedicineId,
                    Batch = batch,
                    MovementType = MovementType.Receipt,
                    QuantityChange = item.OrderedQuantity,
                    Reason = $"Supply {supply.ReferenceNumber}",
                    PerformedBy = SeedUser,
                    OccurredAt = received
                });
            }
        }

        await ReceivedSupplyAsync(medSupply, 150,
            (paracetamol, 300, 1.20m, "PCM-24A11", 400),
            (ibuprofen, 200, 1.60m, "IBU-24B07", 300),
            (amoxicillin, 120, 3.10m, "AMX-23K02", -5),
            (omeprazole, 150, 2.20m, "OMP-24C19", 12));

        await ReceivedSupplyAsync(pharmaLink, 90,
            (amlodipine, 180, 2.40m, "AML-24D03", 500),
            (atorvastatin, 150, 4.10m, "ATV-24D15", 420),
            (metformin, 200, 1.90m, "MET-24E08", 25),
            (salbutamol, 30, 5.80m, "SAL-24E21", 600));

        await ReceivedSupplyAsync(healthLogistics, 35,
            (vitaminD, 100, 3.00m, "VTD-24F02", 700),
            (cetirizine, 120, 1.10m, "CTZ-24F10", 380));

        // Dispensing history spread over the last months, so statistics have something to show.
        (Medicine Medicine, int DaysAgo, int Quantity)[] dispensed =
        [
            (paracetamol, 140, 40), (paracetamol, 110, 55), (paracetamol, 70, 60), (paracetamol, 30, 45), (paracetamol, 6, 30),
            (ibuprofen, 130, 30), (ibuprofen, 95, 35), (ibuprofen, 50, 40), (ibuprofen, 12, 25),
            (amoxicillin, 135, 30), (amoxicillin, 100, 25), (amoxicillin, 60, 15), (amoxicillin, 20, 10),
            (omeprazole, 120, 30), (omeprazole, 75, 35), (omeprazole, 25, 40),
            (amlodipine, 80, 40), (amlodipine, 45, 50), (amlodipine, 10, 30),
            (atorvastatin, 70, 35), (atorvastatin, 40, 40), (atorvastatin, 8, 25),
            (metformin, 85, 50), (metformin, 55, 60), (metformin, 15, 45),
            (salbutamol, 75, 8), (salbutamol, 40, 9), (salbutamol, 5, 5),
            (vitaminD, 30, 20), (vitaminD, 9, 15),
            (cetirizine, 28, 25), (cetirizine, 4, 30)
        ];

        foreach (var (medicine, daysAgo, quantity) in dispensed)
        {
            var batch = batches[medicine];
            batch.QuantityOnHand -= quantity;
            db.Set<StockMovement>().Add(new StockMovement
            {
                MedicineId = medicine.Id,
                Batch = batch,
                MovementType = MovementType.Dispense,
                QuantityChange = -quantity,
                Reason = "Counter sale",
                PerformedBy = SeedUser,
                OccurredAt = now.AddDays(-daysAgo)
            });
        }

        db.Set<Supply>().Add(new Supply
        {
            ReferenceNumber = $"SUP-{now.AddDays(-3):yyyyMMdd}-001",
            SupplierId = pharmaLink.Id,
            Status = SupplyStatus.Ordered,
            OrderDate = now.AddDays(-3),
            ExpectedDeliveryDate = today.AddDays(4),
            Notes = "Urgent: salbutamol below minimum",
            CreatedBy = SeedUser,
            Items =
            [
                new SupplyItem { MedicineId = salbutamol.Id, OrderedQuantity = 60, UnitCost = 5.70m },
                new SupplyItem { MedicineId = azithromycin.Id, OrderedQuantity = 50, UnitCost = 6.20m }
            ]
        });

        await db.SaveChangesAsync();
        logger.LogInformation("Demo data created: {Medicines} medicines, {Batches} batches", medicines.Length, batches.Count);
    }
}
