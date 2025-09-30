# BTL English Learning API Documentation

## 1. Overview

**Base URL**: `https://localhost:7000/api`  
**Framework**: ASP.NET Core 8.0  
**Authentication**: None (Public API)  
**Content-Type**: `application/json`

### Main Features
- User management (registration, login)
- Exercise management by topic
- Learning plan tracking
- Submission and scoring
- Dashboard statistics

---

## 2. Quick Setup

```bash
git clone [repository-url]
cd BTLWebEngLish
dotnet restore
dotnet ef database update
dotnet run
```

**Swagger UI**: `https://localhost:7000/swagger`

---

## 3. API Endpoints

### 🔐 Users

#### User Registration
```http
POST /api/users/register
{
  "username": "johndoe",
  "email": "john@example.com", 
  "password": "password123"
}
```

#### User Login
```http
POST /api/users/login
{
  "email": "john@example.com",
  "passwordHash": "password123"
}
```

#### Get User Information
```http
GET /api/users/{id}
```

#### Pending Exercises
```http
GET /api/users/users/{userId}/exercises/pending
```

### 📚 Exercises

#### Get Exercises by Topic
```http
GET /api/exercises/by-topic
```

**Response:**
```json
[
  {
    "topic": "Grammar",
    "exercises": [
      {
        "id": 1,
        "title": "Present Tense",
        "exerciseType": "Grammar",
        "materials": [...],
        "questions": [...]
      }
    ]
  }
]
```

#### Exercise Details
```http
GET /api/exercises/{id}
```

### 📋 Learning Plans

#### Learning Plans by User
```http
GET /api/learningplans/user/{userId}
```

#### Create New Plan
```http
POST /api/learningplans
{
  "userId": 1,
  "exerciseId": 1,
  "planDate": "2024-01-01",
  "status": "Pending"
}
```

### 📝 Submissions

#### Submit Exercise
```http
POST /api/submissions
{
  "userId": 1,
  "exerciseId": 1,
  "score": 85.5,
  "isCompleted": true,
  "durationMinutes": 30
}
```

#### Get User Submissions
```http
GET /api/submissions/user/{userId}
```

### 📊 Dashboard

#### Overview
```http
GET /api/dashboard/summary/{userId}
```

**Response:**
```json
{
  "streakDays": 5,
  "predictedScore": 685,
  "completedLessons": 10,
  "totalLessons": 25,
  "studyTimeHours": 12
}
```

#### Learning Progress
```http
GET /api/dashboard/progress/{userId}
```

#### Today's Plan
```http
GET /api/dashboard/today/{userId}
```

#### Recent Results
```http
GET /api/dashboard/recent-results/{userId}
```

---

## 4. Code Examples

### JavaScript (Frontend)

```javascript
const API_BASE = 'https://localhost:7000/api';

// Register user
async function registerUser(userData) {
  const response = await fetch(`${API_BASE}/users/register`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(userData)
  });
  return response.json();
}

// Get exercises by topic
async function getExercisesByTopic() {
  const response = await fetch(`${API_BASE}/exercises/by-topic`);
  return response.json();
}

// Submit exercise
async function submitExercise(submission) {
  const response = await fetch(`${API_BASE}/submissions`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(submission)
  });
  return response.json();
}

// Get dashboard
async function getDashboard(userId) {
  const response = await fetch(`${API_BASE}/dashboard/summary/${userId}`);
  return response.json();
}
```

### C# Client

```csharp
public class ApiClient
{
    private readonly HttpClient _http = new();
    private const string BaseUrl = "https://localhost:7000/api";

    public async Task<T> PostAsync<T>(string endpoint, object data)
    {
        var json = JsonSerializer.Serialize(data);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await _http.PostAsync($"{BaseUrl}/{endpoint}", content);
        var result = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<T>(result);
    }

    public async Task<T> GetAsync<T>(string endpoint)
    {
        var response = await _http.GetAsync($"{BaseUrl}/{endpoint}");
        var result = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<T>(result);
    }
}
```

---

## 5. Error Handling

### HTTP Status Codes
- **200**: OK
- **400**: Bad Request (invalid data)
- **401**: Unauthorized (incorrect login information)
- **404**: Not Found (resource not found)

### Common Errors
```json
// Email already exists
{ "message": "Email already exists" }

// Incorrect login information  
{ "message": "Incorrect email or password" }

// User does not exist
{ "message": "User not found" }
```

### Error Handling Example
```javascript
async function apiCall(url, options = {}) {
  try {
    const response = await fetch(url, options);
    if (!response.ok) {
      const error = await response.json();
      throw new Error(error.message);
    }
    return await response.json();
  } catch (error) {
    console.error('API Error:', error.message);
    throw error;
  }
}
```

---

## 6. Data Models

### User Registration
```typescript
interface UserRegisterDto {
  username: string;
  email: string;
  password: string;
}
```

### Exercise
```typescript
interface Exercise {
  id: number;
  title: string;
  exerciseType: string;
  topic: string;
  materials: Material[];
  questions: Question[];
}
```

### Submission
```typescript
interface Submission {
  userId: number;
  exerciseId: number;
  score: number;
  isCompleted: boolean;
  durationMinutes: number;
}
```

---

## 7. Quick Reference

| Endpoint | Method | Purpose |
|----------|--------|---------|
| `/users/register` | POST | Register |
| `/users/login` | POST | Login |
| `/exercises/by-topic` | GET | Get exercises |
| `/submissions` | POST | Submit exercise |
| `/dashboard/summary/{userId}` | GET | Statistics |

---

## 8. Production Notes

🛠️ **Need to implement for production:**
- JWT Authentication
- Password hashing
- Rate limiting
- Input validation
- Error logging

🎨 **Frontend Integration:**
- Use Axios or Fetch API
- Implement error boundaries
- Add loading states
- Cache dashboard data

🔗 **Useful Links:**
- Swagger: `https://localhost:7000/swagger`
- Test with Postman: Import Swagger JSON