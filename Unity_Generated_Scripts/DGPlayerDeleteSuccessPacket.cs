// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGPlayerDeleteSuccessPacket : IMessage<DGPlayerDeleteSuccessPacket>
    {
        private static readonly MessageParser<DGPlayerDeleteSuccessPacket> _parser = new MessageParser<DGPlayerDeleteSuccessPacket>(() => new DGPlayerDeleteSuccessPacket());
        
        public static MessageParser<DGPlayerDeleteSuccessPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGPlayerDeleteSuccessPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint account_index_;
        public uint AccountIndex
        {
            get { return account_index_; }
            set { account_index_ = value; }
        }

        public DGPlayerDeleteSuccessPacket Clone() { return new DGPlayerDeleteSuccessPacket(this); }

        public DGPlayerDeleteSuccessPacket(DGPlayerDeleteSuccessPacket other) : this()
        {
            account_index_ = other.account_index_;
        }

        public override bool Equals(object other) { return Equals(other as DGPlayerDeleteSuccessPacket); }
        
        public bool Equals(DGPlayerDeleteSuccessPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGPlayerDeleteSuccessPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
