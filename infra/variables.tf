# ── Vercel ────────────────────────────────────────────────────────────────────

variable "vercel_api_token" {
  description = "Vercel API token for project management."
  type        = string
  sensitive   = true
}

variable "vercel_team_id" {
  description = "Vercel team or org ID."
  type        = string
  sensitive   = true
}

variable "api_base_url" {
  description = "Backend API URL injected into the Vercel frontend build as VITE_API_BASE_URL."
  type        = string
}

# ── Upstash (Redis) ───────────────────────────────────────────────────────────

variable "upstash_email" {
  description = "Upstash account email address."
  type        = string
  sensitive   = true
}

variable "upstash_api_key" {
  description = "Upstash account API key."
  type        = string
  sensitive   = true
}

variable "upstash_region" {
  description = "Upstash Redis region (e.g. us-east-1)."
  type        = string
  default     = "us-east-1"
}

# ── Supabase (PostgreSQL) ─────────────────────────────────────────────────────

variable "supabase_db_password" {
  description = "Supabase PostgreSQL database password."
  type        = string
  sensitive   = true
}

# ── Railway (Backend) ─────────────────────────────────────────────────────────

variable "railway_api_token" {
  description = "Railway API token for backend service deployment."
  type        = string
  sensitive   = true
}
