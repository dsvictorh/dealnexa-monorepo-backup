

export interface Auth0Action {
   name: string;
   code: string;
   runtime?: string;
   dependencies?: { name: string; version: string }[];
   secrets?: { name: string; value: string }[];
   supported_triggers: {
      id: string;
      version: string;
   }[];
}

export interface DeployedAction {
   id: string;
   name: string;
   code: string;
   runtime: string;
   status: string;
}
