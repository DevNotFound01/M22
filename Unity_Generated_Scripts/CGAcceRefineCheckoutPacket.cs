// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGAcceRefineCheckoutPacket : IMessage<CGAcceRefineCheckoutPacket>
    {
        private static readonly MessageParser<CGAcceRefineCheckoutPacket> _parser = new MessageParser<CGAcceRefineCheckoutPacket>(() => new CGAcceRefineCheckoutPacket());
        
        public static MessageParser<CGAcceRefineCheckoutPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGAcceRefineCheckoutPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint acce_pos_;
        public uint AccePos
        {
            get { return acce_pos_; }
            set { acce_pos_ = value; }
        }

        public CGAcceRefineCheckoutPacket Clone() { return new CGAcceRefineCheckoutPacket(this); }

        public CGAcceRefineCheckoutPacket(CGAcceRefineCheckoutPacket other) : this()
        {
            acce_pos_ = other.acce_pos_;
        }

        public override bool Equals(object other) { return Equals(other as CGAcceRefineCheckoutPacket); }
        
        public bool Equals(CGAcceRefineCheckoutPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGAcceRefineCheckoutPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
