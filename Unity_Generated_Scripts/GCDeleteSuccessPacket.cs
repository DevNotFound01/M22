// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCDeleteSuccessPacket : IMessage<GCDeleteSuccessPacket>
    {
        private static readonly MessageParser<GCDeleteSuccessPacket> _parser = new MessageParser<GCDeleteSuccessPacket>(() => new GCDeleteSuccessPacket());
        
        public static MessageParser<GCDeleteSuccessPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCDeleteSuccessPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint account_index_;
        public uint AccountIndex
        {
            get { return account_index_; }
            set { account_index_ = value; }
        }

        public GCDeleteSuccessPacket Clone() { return new GCDeleteSuccessPacket(this); }

        public GCDeleteSuccessPacket(GCDeleteSuccessPacket other) : this()
        {
            account_index_ = other.account_index_;
        }

        public override bool Equals(object other) { return Equals(other as GCDeleteSuccessPacket); }
        
        public bool Equals(GCDeleteSuccessPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCDeleteSuccessPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
