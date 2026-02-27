# API Testing Guide

**Last Updated:** Feb 22, 2026  
**API URL:** http://localhost:5170  
**Status:** ✅ Running

---

## Testing Strategy

### 1. Manual Testing (Swagger UI)
### 2. HTTP File Testing (VS Code REST Client)
### 3. Unit Testing (xUnit)
### 4. Integration Testing

---

## 1. Manual Testing with Swagger UI

**Access:** http://localhost:5170

### Step 1: Test Without Authentication (Expected: 401 Unauthorized)

**Endpoint:** `GET /api/voting/bills`

**Expected Response:**
```json
{
  "status": 401,
  "title": "Unauthorized"
}
```

✅ **This is correct** - All endpoints require authentication.

---

## 2. Getting JWT Token for Testing

### Option A: Using External ID User Flow (Recommended for Full Test)

1. **Open Authorization URL in browser:**
   ```
   https://pinioniam6846.ciamlogin.com/Pinioniam6846.onmicrosoft.com/oauth2/v2.0/authorize?client_id=4e6d31ea-9f6d-4acc-97f3-e97c1332dcec&response_type=id_token&redirect_uri=http://localhost:3000/auth/callback&scope=openid%20profile%20email&response_mode=fragment&nonce=test123&state=test456
   ```

2. **Login with Google account**
   - The account configured in External ID tenant

3. **Extract token from redirect URL:**
   - URL will be: `http://localhost:3000/auth/callback#id_token=LONG_JWT_HERE`
   - Copy the JWT token after `id_token=`

4. **Use token in Swagger:**
   - Click "Authorize" button
   - Enter: `Bearer YOUR_TOKEN_HERE`
   - Click "Authorize"

### Option B: Using Pre-Generated Token (Quick Test)

**Note:** Tokens expire after 1 hour. Generate fresh token when needed.

---

## 3. Testing API Endpoints

### Test 1: Get Current User Info

**Endpoint:** `GET /api/auth/me`  
**Authorization:** Required (Bearer token)

**Expected Response (First User):**
```json
{
  "userId": "guid-here",
  "email": "your-email@gmail.com",
  "displayName": "Your Name",
  "roles": ["Admin"],
  "isAdmin": true
}
```

**What Happens:**
- User auto-created in database
- First user gets Admin role automatically
- User mapped from External ID `oid` claim to internal `UserId`

---

### Test 2: List All Bills

**Endpoint:** `GET /api/voting/bills`  
**Authorization:** Required

**Expected Response:**
```json
[
  {
    "billId": 1,
    "title": "Infrastructure Investment Act 2026",
    "description": "Federal funding for roads, bridges, and broadband infrastructure across the nation",
    "isActive": true,
    "options": [
      {
        "optionId": 1,
        "optionText": "Yes",
        "displayOrder": 1
      },
      {
        "optionId": 2,
        "optionText": "No",
        "displayOrder": 2
      },
      {
        "optionId": 3,
        "optionText": "Abstain",
        "displayOrder": 3
      }
    ]
  },
  {
    "billId": 2,
    "title": "Climate Action and Clean Energy Act",
    "description": "...",
    "isActive": true,
    "options": [...]
  },
  ...
]
```

---

### Test 3: Cast a Vote

**Endpoint:** `POST /api/voting/vote`  
**Authorization:** Required

**Request Body:**
```json
{
  "billId": 1,
  "optionId": 1
}
```

**Expected Response (Success):**
```json
{
  "message": "Vote cast successfully"
}
```

**Expected Response (Already Voted):**
```json
{
  "message": "Vote cast successfully"
}
```
Note: Vote is updated, not rejected. User can change their vote.

**What Happens Internally:**
1. Backend extracts `oid` from JWT
2. Maps `oid` to `UserId` from Users table
3. Generates vote hash: `SHA256(UserId + BillId + Salt)`
4. Checks if hash exists:
   - If exists → UPDATE vote option
   - If not exists → INSERT new vote
5. **Vote is anonymous** - no UserId stored in Votes table

---

### Test 4: Check If User Voted

**Endpoint:** `GET /api/voting/bills/1/has-voted`  
**Authorization:** Required

**Expected Response:**
```json
{
  "hasVoted": true
}
```

**After First Vote:**
```json
{
  "hasVoted": true
}
```

**Before First Vote:**
```json
{
  "hasVoted": false
}
```

---

### Test 5: Get Vote Results

**Endpoint:** `GET /api/voting/bills/1/results`  
**Authorization:** Required

**Expected Response:**
```json
{
  "billId": 1,
  "title": "Infrastructure Investment Act 2026",
  "description": "Federal funding for roads, bridges, and broadband infrastructure across the nation",
  "totalVotes": 1,
  "options": [
    {
      "optionId": 1,
      "optionText": "Yes",
      "voteCount": 1,
      "percentage": 100.0,
      "displayOrder": 1
    },
    {
      "optionId": 2,
      "optionText": "No",
      "voteCount": 0,
      "percentage": 0.0,
      "displayOrder": 2
    },
    {
      "optionId": 3,
      "optionText": "Abstain",
      "voteCount": 0,
      "percentage": 0.0,
      "displayOrder": 3
    }
  ]
}
```

---

### Test 6: Assign Role (Admin Only)

**Endpoint:** `POST /api/admin/assign-role`  
**Authorization:** Required (Admin role)

**Request Body:**
```json
{
  "userId": "user-guid-here",
  "role": "GovernmentWorker"
}
```

**Expected Response (Success):**
```json
{
  "message": "Role assigned successfully"
}
```

**Expected Response (Not Admin):**
```
403 Forbidden
```

**Valid Roles:**
- `Citizen`
- `GovernmentWorker`
- `NGO`
- `Press`
- `Investor`
- `Other`
- `Admin`

---

## 4. Testing Anonymous Voting

### Verify Vote Anonymity in Database

**Direct Database Query:**
```bash
sqlite3 pinion-voting.db
```

```sql
-- Check Votes table (should have NO UserId column)
SELECT * FROM Votes;
```

**Expected Result:**
```
VoteId|BillId|OptionId|VoteHash|VotedAt
1|1|1|A5F3B2C1D4E5F6G7H8I9J0K1L2M3N4O5P6Q7R8S9T0U1V2W3X4Y5Z6|2026-02-22 01:02:45
```

**Key Observations:**
- ✅ No `UserId` column exists
- ✅ Only `VoteHash` present
- ✅ Vote cannot be traced to user identity

**Verify User Mapping:**
```sql
-- Check Users table
SELECT UserId, Email, DisplayName FROM Users;

-- Check UserRoles table
SELECT u.Email, ur.Role 
FROM Users u 
JOIN UserRoles ur ON u.UserId = ur.UserId;
```

**Expected:**
```
Email: your-email@gmail.com
Role: Admin
```

---

## 5. Testing Vote Hash Mechanism

### Test Duplicate Vote Prevention

1. **Cast vote on Bill 1, Option 1** (using same JWT token)
2. **Try to cast vote on Bill 1, Option 2** (using same JWT token)

**Expected Behavior:**
- Vote is **updated** to Option 2
- No duplicate vote created
- Same `VoteHash` remains

**Verify in Database:**
```sql
-- Should only have 1 vote per user per bill
SELECT VoteHash, BillId, OptionId, VotedAt 
FROM Votes 
WHERE BillId = 1;
```

**Result:** Only 1 row, with updated `OptionId` and `VotedAt`

---

## 6. Testing RBAC

### Test 1: Regular User Cannot Assign Roles

1. Create second user (login with different Google account)
2. User will get default `Citizen` role
3. Try to call `POST /api/admin/assign-role`

**Expected:** `403 Forbidden`

### Test 2: Admin Can Assign Roles

1. Use first user (Admin) token
2. Call `POST /api/admin/assign-role` with second user's `UserId`

**Expected:** `200 OK` with success message

### Test 3: Verify Role Assignment

1. Login as second user
2. Call `GET /api/auth/me`

**Expected Response:**
```json
{
  "userId": "...",
  "email": "second-user@gmail.com",
  "roles": ["Citizen", "GovernmentWorker"],
  "isAdmin": false
}
```

---

## 7. Error Scenarios to Test

### Invalid JWT Token
**Request:** Any endpoint with invalid/expired token  
**Expected:** `401 Unauthorized`

### Invalid Bill ID
**Request:** `POST /api/voting/vote` with `billId: 999`  
**Expected:** `400 Bad Request` - "Failed to cast vote"

### Invalid Option ID
**Request:** `POST /api/voting/vote` with `optionId: 999`  
**Expected:** `400 Bad Request` - "Failed to cast vote"

### Invalid Role Name
**Request:** `POST /api/admin/assign-role` with `role: "InvalidRole"`  
**Expected:** `400 Bad Request` - "Failed to assign role"

---

## 8. Performance Testing

### Test Vote Hashing Performance

**Scenario:** 1000 concurrent votes

**Expected:**
- Vote hash generation: < 5ms
- Database insert: < 10ms
- Total request: < 50ms

**Bottlenecks to Watch:**
- Azure Key Vault API call (if configured)
- SQLite write locks (concurrent writes)

---

## 9. Security Testing

### Test 1: SQL Injection
**Attempt:** Inject SQL in request parameters  
**Expected:** EF Core parameterized queries prevent injection

### Test 2: XSS in Vote Results
**Attempt:** Create bill with malicious HTML in description  
**Expected:** API returns JSON (no HTML rendering)

### Test 3: JWT Validation
**Attempt:** Modify JWT payload  
**Expected:** Signature validation fails → 401 Unauthorized

### Test 4: CORS Protection
**Attempt:** Call API from unauthorized origin  
**Expected:** CORS error (only localhost:3000 and localhost:5173 allowed)

---

## 10. Database State Verification

### Check Auto-Seeded Data

```sql
-- Bills
SELECT * FROM Bills;
-- Expected: 4 bills (Infrastructure, Climate, Healthcare, Education)

-- Bill Options
SELECT * FROM BillOptions;
-- Expected: 12 options (3 per bill: Yes/No/Abstain)

-- Users (after first login)
SELECT * FROM Users;
-- Expected: 1+ users

-- User Roles (after first login)
SELECT * FROM UserRoles;
-- Expected: First user has Admin role

-- Votes (after voting)
SELECT * FROM Votes;
-- Expected: Vote records with VoteHash, no UserId
```

---

## 11. Test Results Summary

| Test Case | Status | Notes |
|-----------|--------|-------|
| Swagger UI accessible | ✅ | http://localhost:5170 |
| Unauthenticated access blocked | ✅ | Returns 401 |
| JWT authentication | ⏳ | Requires External ID token |
| User auto-creation | ⏳ | Test with first login |
| Admin auto-assignment | ⏳ | First user only |
| Vote casting | ⏳ | Test with JWT |
| Vote anonymity | ✅ | Verified in schema |
| Vote hash uniqueness | ⏳ | Test duplicate voting |
| RBAC enforcement | ⏳ | Test admin endpoints |
| Database seeding | ✅ | 4 bills created |

---

## Next Steps for Complete Testing

1. **Get JWT Token** from External ID
2. **Test Full User Flow:**
   - Login → Auto-create user → Check admin role
   - List bills → Cast vote → Check results
   - Try to vote again → Verify vote updated
3. **Test Second User:**
   - Different Google account → Check Citizen role
   - Verify cannot access admin endpoints
4. **Verify Database:**
   - Check vote anonymity
   - Verify hash uniqueness
   - Confirm no UserId in Votes table

---

## Troubleshooting

**Issue:** 401 Unauthorized on all endpoints  
**Solution:** This is expected. All endpoints require JWT authentication from External ID.

**Issue:** Token expired  
**Solution:** Generate new token from External ID authorization URL.

**Issue:** "User not found" error  
**Solution:** Call `GET /api/auth/me` first to create user in database.

**Issue:** Vote hash collision  
**Solution:** This indicates user already voted. Vote is updated, not rejected.

**Issue:** SQLite database locked  
**Solution:** Only one write operation at a time. This is expected for SQLite. Use SQL Server for production.
