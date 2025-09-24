# yourCFO Time Tracking & KRA Management System

## Overview

yourCFO is a comprehensive time tracking and KRA (Key Result Area) management system designed specifically for financial services teams. The application features a React-based frontend with TypeScript, an Express.js backend, and includes advanced features like department-wise todo management, comprehensive reporting with Excel export capabilities, and mobile app support through Capacitor. The system is built with a focus on professional design, data accuracy, and productivity tracking for financial service organizations.

## User Preferences

Preferred communication style: Simple, everyday language.

## System Architecture

### Frontend Architecture
- **Framework**: React 18 with TypeScript for type-safe component development
- **Routing**: Wouter for lightweight client-side routing
- **State Management**: TanStack Query (React Query) v5 for server state management and caching
- **UI Framework**: Radix UI components with shadcn/ui design system for consistent, accessible interfaces
- **Styling**: Tailwind CSS with custom CSS variables for theming and brand color consistency
- **Build Tool**: Vite for fast development and optimized production builds
- **Mobile Support**: Capacitor for native mobile app deployment with Android support

### Backend Architecture
- **Runtime**: Node.js with Express.js REST API framework
- **Database ORM**: Drizzle ORM with PostgreSQL dialect for type-safe database operations
- **Authentication**: Session-based authentication using express-session with MemoryStore
- **Security**: Rate limiting, CSRF protection, secure session cookies, and role-based access control
- **File Processing**: Excel.js for advanced KRA report generation with professional formatting
- **Mobile API Support**: CORS and secure cookie handling for Capacitor integration

### Database Design
- **Primary Database**: PostgreSQL with connection pooling via Neon serverless
- **Schema Management**: Drizzle Kit for migrations and schema updates
- **Core Entities**: Users, Employees, Tasks, Time Entries, Todos, Departments with proper foreign key relationships
- **Advanced Features**: Todo-task linking system with retrospective effects, hidden task management, and favorites system

### Authentication & Authorization
- **Dual Authentication**: Supports both admin user accounts (username/password) and employee phone-based authentication
- **Role-Based Access**: Admin, team lead, and employee roles with appropriate permissions
- **Session Security**: HTTP-only cookies, session regeneration on login, and secure production settings
- **Mobile Security**: Capacitor-compatible authentication with absolute URL handling for native apps

### Reporting System
- **KRA Report Generation**: Advanced Excel report generator with professional formatting, brand colors, and comprehensive metrics
- **Pivot Analysis**: Team-wide performance analysis with grouping and filtering capabilities
- **Real-time Analytics**: Dashboard metrics, achievement tracking, and productivity insights
- **Export Capabilities**: Excel file generation with proper MIME types and download handling

### Task Management System
- **Todo Templates**: Department-specific task templates with estimated hours and descriptions
- **Task Linking**: Bulk operations to link existing tasks to todo templates for consistency
- **Retrospective Effects**: Changes to todo names and estimated hours automatically reflect across all linked tasks
- **Display Logic**: Centralized helper functions ensure consistent task display using todo data when available

### Mobile Application
- **Capacitor Integration**: Native Android app support with web-to-native bridge
- **Security Configuration**: HTTPS-only navigation with allowlisted domains
- **Asset Management**: Optimized asset handling and build output configuration
- **Native Features**: HTTP client integration and platform-specific optimizations

## External Dependencies

### Database Services
- **Neon PostgreSQL**: Serverless PostgreSQL database with connection pooling and auto-scaling
- **Database URL**: Environment-based configuration with fail-fast validation

### Cloud Storage
- **Google Cloud Storage**: Object storage service for file uploads and attachments
- **Replit Sidecar**: Authentication integration for Google Cloud services
- **Access Control**: Custom ACL system for secure file sharing and permissions

### Authentication Services
- **bcrypt**: Password hashing for secure user credential storage
- **Session Management**: Express-session with configurable store backends

### Reporting Libraries
- **ExcelJS**: Advanced Excel file generation with formatting, charts, and professional styling
- **Chart Libraries**: Recharts for web-based data visualization and analytics dashboards

### Development Tools
- **TypeScript**: Full-stack type safety with shared schema definitions
- **ESBuild**: Fast bundling for production server builds
- **Vite Plugins**: Development error overlay and Replit-specific tooling integration

### Mobile Development
- **Capacitor CLI**: Mobile app building and deployment tools
- **Android SDK**: Native Android functionality and build tools
- **Asset Generation**: Automated icon and splash screen generation for mobile apps

### External APIs
- **OpenAI GPT-4o**: Advanced task parsing and natural language processing for employee inputs
- **Telegram Bot API**: Optional messaging integration for employee notifications (currently simplified)

### Production Infrastructure
- **Environment Variables**: Secure configuration management for database URLs, API keys, and session secrets
- **Rate Limiting**: Express-rate-limit for API protection and brute force prevention
- **CORS Configuration**: Secure cross-origin resource sharing for mobile app integration