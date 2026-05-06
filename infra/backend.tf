terraform {
  # Remote state stored in Terraform Cloud — not in the repository.
  # Credentials are in backend.hcl (excluded from git via .gitignore).
  backend "remote" {
    hostname     = "app.terraform.io"
    organization = "propeliq"

    workspaces {
      # Workspace naming convention: propeliq-staging / propeliq-production
      prefix = "propeliq-"
    }
  }
}
