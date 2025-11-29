### Part 1: Task Description

**Full-stack application for creating contact forms, managing and searching submitted data.**

1. **Backend Startup** (separate terminal window):

```bash
cd server
dotnet run
```

API documentation: http://localhost:5138/swagger

2. **Frontend Startup** (separate terminal window):

```bash
cd web
yarn install
yarn dev
```

Main application: http://localhost:5173

---

### Part 2: Task Description

**Solution for Handling Large Files (~100MB)**

Based on my experience in developing microservices platforms, particularly working with MediaService, here's how I would organize the handling of large files in the forms system:

**Solution Architecture:**
- Dedicated FileService as a separate microservice for file operations
- Direct upload to S3/MinIO - files bypass the main backend
- Pre-signed URLs - frontend receives temporary links for upload and download
- Chunked upload - splitting files into 10-20MB parts for enhanced reliability

**Workflow:**
1. `POST /api/files/upload-request` - frontend requests upload URL
2. Direct file upload to S3 (bypassing our server)
3. `POST /api/submissions` - form submission with references to uploaded files
4. `GET /api/files/{id}/download` - retrieve signed URL for download

**Advantages of this approach:**
- **Scalability** - S3 handles thousands of concurrent uploads
- **Reliability** - chunked upload with resume capability for interrupted transfers
- **Performance** - main server isn't burdened with file transfers
- **Security** - temporary URLs don't provide access to internal network

This architecture has been successfully tested in real projects and ensures stable operation with large volumes of file data.

