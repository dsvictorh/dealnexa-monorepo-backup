export type CreatePaymentMethodDto = {
   paymentMethodId: string;
};

export type EditPaymentMethodDto = {
   expMonth: number;
   expYear: number;
};

export type ReplacePaymentMethodDto = {
   newPaymentMethodId: string;
};
