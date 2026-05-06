terraform {
  required_version = ">= 1.6.0"

  required_providers {
    vercel = {
      source  = "vercel/vercel"
      version = "~> 1.0"
    }
    upstash = {
      source  = "upstash/upstash"
      version = "~> 1.5"
    }
  }
}

# ── Provider configuration ────────────────────────────────────────────────────
# All credentials consumed from TF_VAR_* environment variables — never hardcoded.

provider "vercel" {
  api_token = var.vercel_api_token
  team      = var.vercel_team_id
}

provider "upstash" {
  email   = var.upstash_email
  api_key = var.upstash_api_key
}

# ── Vercel — Frontend project ─────────────────────────────────────────────────
resource "vercel_project" "frontend" {
  name      = "propeliq-${terraform.workspace}"
  framework = "vite"

  environment = [
    {
      key    = "VITE_API_BASE_URL"
      value  = var.api_base_url
      target = ["production", "preview"]
    }
  ]
}

# ── Upstash — Redis cache ─────────────────────────────────────────────────────
resource "upstash_redis_database" "cache" {
  database_name = "propeliq-cache-${terraform.workspace}"
  region        = var.upstash_region
  tls           = true
}
