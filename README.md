# Smart URL Shortener API

A RESTful URL Shortener API built using ASP.NET Core and PostgreSQL. It allows users to create and manage short URLs, generate QR codes and track URL visits.

## Live Demo

- **Live API:** https://smarturlshortenerapi.onrender.com
- **Swagger:** https://smarturlshortenerapi.onrender.com/swagger

## Features

- User Registration and Login
- JWT Authentication and Authorisation
- Password Hashing using BCrypt
- Short URL Generation with Custom Short Codes
- Duplicate Short Code Prevention
- URL Redirection
- Optional URL Expiration and Expiry Date Updates
- QR Code Generation and Download
- Visit Tracking and Dashboard Analytics
- Search, Sorting and Pagination
- Update and Delete URLs
- Global Exception Handling and Request Logging

## Tech Stack

- C#
- ASP.NET Core Web API
- Entity Framework Core
- PostgreSQL
- JWT Authentication
- BCrypt
- QRCoder
- Swagger / OpenAPI
- Render
- Neon PostgreSQL

## API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| POST | `/api/Auth/register` | Register a user |
| POST | `/api/Auth/login` | User login |
| POST | `/api/Url/shorten` | Create a short URL |
| GET | `/api/Url/all` | Get URLs with search and pagination |
| GET | `/api/Url/dashboard` | Get dashboard statistics |
| GET | `/api/Url/stats/{shortCode}` | Get URL visit statistics |
| PUT | `/api/Url/{shortCode}` | Update URL and expiry date |
| DELETE | `/api/Url/{shortCode}` | Delete a short URL |
| GET | `/api/Url/qrcode/{shortCode}` | Generate QR code |
| GET | `/api/Url/qrcode/{shortCode}/download` | Download QR code |
| GET | `/{shortCode}` | Redirect to original URL |

## Deployment

- **Backend:** Render
- **Database:** Neon PostgreSQL

## Author

**Pratul Kumar**

GitHub: https://github.com/PratulIsLive

## License

MIT License
