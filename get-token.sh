#!/bin/bash

# External ID Token URL
AUTH_URL="https://bc49d8a1-6f08-4396-851d-3facd8c23ed6.ciamlogin.com/bc49d8a1-6f08-4396-851d-3facd8c23ed6/oauth2/v2.0/authorize?client_id=4e6d31ea-9f6d-4acc-97f3-e97c1332dcec&response_type=id_token&redirect_uri=http://localhost:3000/auth/callback&scope=openid%20profile%20email&response_mode=fragment&nonce=test123&state=test456"

echo "============================================"
echo "GET FRESH JWT TOKEN"
echo "============================================"
echo ""
echo "1. Open this URL in your browser:"
echo ""
echo "$AUTH_URL"
echo ""
echo "2. Login with your Google account"
echo ""
echo "3. After redirect, copy the id_token from URL:"
echo "   http://localhost:3000/auth/callback#id_token=COPY_THIS_LONG_STRING"
echo ""
echo "4. Paste the token below and press ENTER:"
echo ""
read -r TOKEN

if [ -z "$TOKEN" ]; then
    echo "ERROR: No token provided"
    exit 1
fi

echo ""
echo "============================================"
echo "TESTING API WITH YOUR TOKEN"
echo "============================================"
echo ""

# Test 1: Get user info
echo "Test 1: GET /api/auth/me"
curl -i http://localhost:5170/api/auth/me -H "Authorization: Bearer $TOKEN"
echo ""
echo ""

# Test 2: List bills
echo "Test 2: GET /api/voting/bills"
curl -s http://localhost:5170/api/voting/bills -H "Authorization: Bearer $TOKEN" | jq '.[0] | {billId, title}'
echo ""
echo ""

# Test 3: Cast vote
echo "Test 3: POST /api/voting/vote (Bill 1, Option 1 - Yes)"
curl -s -X POST http://localhost:5170/api/voting/vote \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d '{"billId":1,"optionId":1}' | jq
echo ""

# Test 4: Check results
echo "Test 4: GET /api/voting/bills/1/results"
curl -s http://localhost:5170/api/voting/bills/1/results -H "Authorization: Bearer $TOKEN" | jq '{billId, title, totalVotes, options: [.options[] | {optionText, voteCount, percentage}]}'
echo ""

echo "============================================"
echo "ALL TESTS COMPLETE"
echo "============================================"
