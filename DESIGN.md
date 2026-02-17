# Design Note - מנוע תהליכים עסקיים

## חלוקת CQRS (Command Query Responsibility Segregation)

### Commands (פקודות כתיבה)
פעולות שמשנות מצב במערכת:
- **CreateProjectCommand** - יצירת פרויקט חדש
- **UpdateProjectCommand** - עדכון פרויקט קיים
- **DeleteProjectCommand** - מחיקת פרויקט

כל Command עובר דרך Handler ייעודי שמבצע validation ופעולות כתיבה ל-DB.

### Queries (שאילתות קריאה)
פעולות שרק קוראות נתונים ולא משנות מצב:
- **GetAllProjectsQuery** - שליפת כל הפרויקטים
- **GetProjectByIdQuery** - שליפת פרויקט בודד

כל Query עובר דרך Handler שמבצע רק קריאה מה-DB.

**יתרון CQRS**: הפרדה ברורה בין קריאה לכתיבה, קל לתחזוקה, אפשר לבצע אופטימיזציה נפרדת לכל צד.

---

## מבנה Collection ב-MongoDB

### Collection: `Projects`

```json
{
  "_id": ObjectId("..."),
  "processName": "תהליך אישור מסמכים",
  "processDescription": "תהליך לאישור מסמכים בין משתמש למשרד",
  "stages": ["UserToOffice", "OfficeToUser"],
  "createdAt": ISODate("2024-01-15T10:30:00Z"),
  "updatedAt": ISODate("2024-01-15T10:30:00Z")
}
```

### בחירת מבנה:
- **_id** - מזהה ייחודי אוטומטי של MongoDB (ObjectId)
- **stages** - מערך של strings לגמישות בהוספת/הסרת שלבים
- **createdAt/updatedAt** - מעקב אחר שינויים ויצירה

### Index מומלץ:
```javascript
db.Projects.createIndex({ "processName": 1 })
```
**סיבה**: חיפוש לפי שם תהליך הוא תרחיש שימוש נפוץ, והאינדקס ישפר ביצועים משמעותית בשאילתות חיפוש.

---

## טיפול ב-Concurrency (עדכונים מקבילים)

### הבעיה:
שני משתמשים מעדכנים את אותו פרויקט בו-זמנית - עלול לגרום לאובדן נתונים.

### פתרון מומלץ - Optimistic Locking:

1. **הוספת שדה Version**:
```csharp
[BsonElement("version")]
public int Version { get; set; } = 0;
```

2. **בעדכון - בדיקת גרסה**:
```csharp
var filter = Builders<Project>.Filter.And(
    Builders<Project>.Filter.Eq(p => p.Id, request.Id),
    Builders<Project>.Filter.Eq(p => p.Version, currentVersion)
);
var update = Builders<Project>.Update
    .Set(p => p.ProcessName, request.ProcessName)
    .Inc(p => p.Version, 1);
```

3. **אם העדכון נכשל** (Version השתנה) - החזר שגיאת Conflict (409) למשתמש.

**יתרון**: לא נועל את ה-DB, ביצועים טובים, מתאים למערכות עם עדכונים נדירים.

**חלופה**: Pessimistic Locking - נעילת השורה בזמן קריאה, מתאים למערכות עם עדכונים תכופים.
