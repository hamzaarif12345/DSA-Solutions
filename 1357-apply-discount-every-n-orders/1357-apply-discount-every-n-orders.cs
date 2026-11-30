public class Cashier {
    int n;
    int discount;
    Dictionary<int,int> d = new Dictionary<int,int>();
    int count =0;
    public Cashier(int n, int discount, int[] products, int[] prices) {
        this.n =n;
        this.discount = discount;
        for(int i =0;i<products.Length;i++){
            d[products[i]] = prices[i];
        }
    }
    
    public double GetBill(int[] product, int[] amount) {
        count++;
        double b= 0;
        for(int i = 0;i < product.Length; i++){
            b+= (d[product[i]]) * amount[i];
        }
        if(count%n == 0){
            b*=((100-discount)/100.00);
        }
        return b;
    }
}

/**
 * Your Cashier object will be instantiated and called as such:
 * Cashier obj = new Cashier(n, discount, products, prices);
 * double param_1 = obj.GetBill(product,amount);
 */