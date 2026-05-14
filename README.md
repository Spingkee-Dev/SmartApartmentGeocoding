# Smart Apartment Data - Geocoding Cache Lambda

## Overview

This project is a C# .NET 7 AWS Lambda solution that exposes a GET endpoint for geocoding U.S. addresses.

The function receives an address, checks DynamoDB for a valid cached Google Geocoding response, and returns the cached response when it is still valid. If the cache is missing or older than 30 days, the function calls Google Geocoding API, stores the full JSON response in DynamoDB, and returns the response to the caller.

## Architecture

API Gateway HTTP API
-> AWS Lambda
-> DynamoDB cache
-> Google Geocoding API

## Endpoint

GET /Geocode?address={address}

Example:

/Geocode?address=70 Vanderbilt Ave, New York, NY 10017, United States

## Environment Variables

GOOGLE_GEOCODING_API_KEY
DYNAMODB_TABLE_NAME
CACHE_DAYS
GOOGLE_GEOCODING_BASE_URL

## Cache Behavior

- First request for an address: cache miss, call Google, save response.
- Later request within 30 days: cache hit, return DynamoDB response.
- After 30 days: treat cache as expired, call Google again, refresh DynamoDB.

## Production Readiness

The solution includes:

- Dependency injection
- Clear separation of services, repositories, and clients
- Environment-based configuration
- No hard-coded secrets
- CloudWatch logging
- DynamoDB TTL support
- Manual expiration validation
- Basic error handling