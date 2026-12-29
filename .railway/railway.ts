import { defineRailway, github, project, service } from "railway/iac";
// This repository manages only its own resources in the environment. Other
// repositories export their own partial name.
// See https://docs.railway.com/infrastructure-as-code#multi-repo-projects
export const partial = "lamp-wisdom-backend";
export default defineRailway(() => {
  const lampWisdomBackend = service("lamp-wisdom-backend", {
    source: github("Luthadow/lamp-of-wisdom", { branch: "master", checkSuites: false }),
    build: { buildEnvironment: "V3", builder: "DOCKERFILE", dockerfilePath: "backend/Dockerfile" },
    replicas: { "iad": 1 },
  });

  return project("pretty-optimism", {
    variables: { managed: false },
    resources: [lampWisdomBackend],
  });
});
