public class Solution {
    public ListNode Partition(ListNode head, int x) {
        ListNode temp2 = new ListNode();
        ListNode temp3 = new ListNode();
		ListNode t2 = temp2;
        ListNode t3 = temp3;
		ListNode temp = head;

        while (temp != null) {
            ListNode t = temp.next;
            temp.next = null;

            if (temp.val < x) {
                temp2.next = temp;
                temp2 = temp2.next;
            }
            else {
                temp3.next = temp;
                temp3 = temp3.next;
            }

            temp = t;
        }

        temp2.next = t3.next;

        return t2.next;
    }
}