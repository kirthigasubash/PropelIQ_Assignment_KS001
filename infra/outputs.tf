output "vercel_project_url" {
  description = "Deployed Vercel frontend URL."
  value       = "https://${vercel_project.frontend.name}.vercel.app"
}

output "upstash_redis_url" {
  description = "Upstash Redis connection URL (sensitive)."
  value       = upstash_redis_database.cache.redis_url
  sensitive   = true
}
