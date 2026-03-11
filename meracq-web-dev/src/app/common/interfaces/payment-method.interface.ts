export type PaymentMethod = {
   stripePaymentMethodId: string;
   type: string;
   last4?: string;
   brand?: string;
   expMonth?: number;
   expYear?: number;
   isDefault: boolean;
};
