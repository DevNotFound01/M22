// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGLoginSuccessPacket : IMessage<DGLoginSuccessPacket>
    {
        private static readonly MessageParser<DGLoginSuccessPacket> _parser = new MessageParser<DGLoginSuccessPacket>(() => new DGLoginSuccessPacket());
        
        public static MessageParser<DGLoginSuccessPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGLoginSuccessPacket() { OnConstruction(); }

        partial void OnConstruction();

        private TAccountTable account_info_;
        public TAccountTable AccountInfo
        {
            get { return account_info_; }
            set { account_info_ = value; }
        }

        public DGLoginSuccessPacket Clone() { return new DGLoginSuccessPacket(this); }

        public DGLoginSuccessPacket(DGLoginSuccessPacket other) : this()
        {
            account_info_ = other.account_info_;
        }

        public override bool Equals(object other) { return Equals(other as DGLoginSuccessPacket); }
        
        public bool Equals(DGLoginSuccessPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGLoginSuccessPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
