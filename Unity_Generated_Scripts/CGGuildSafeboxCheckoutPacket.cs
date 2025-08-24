// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGGuildSafeboxCheckoutPacket : IMessage<CGGuildSafeboxCheckoutPacket>
    {
        private static readonly MessageParser<CGGuildSafeboxCheckoutPacket> _parser = new MessageParser<CGGuildSafeboxCheckoutPacket>(() => new CGGuildSafeboxCheckoutPacket());
        
        public static MessageParser<CGGuildSafeboxCheckoutPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGGuildSafeboxCheckoutPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint safebox_pos_;
        public uint SafeboxPos
        {
            get { return safebox_pos_; }
            set { safebox_pos_ = value; }
        }

        private TItemPos item_pos_;
        public TItemPos ItemPos
        {
            get { return item_pos_; }
            set { item_pos_ = value; }
        }

        public CGGuildSafeboxCheckoutPacket Clone() { return new CGGuildSafeboxCheckoutPacket(this); }

        public CGGuildSafeboxCheckoutPacket(CGGuildSafeboxCheckoutPacket other) : this()
        {
            safebox_pos_ = other.safebox_pos_;
            item_pos_ = other.item_pos_;
        }

        public override bool Equals(object other) { return Equals(other as CGGuildSafeboxCheckoutPacket); }
        
        public bool Equals(CGGuildSafeboxCheckoutPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGGuildSafeboxCheckoutPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
