// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCAuthSuccessPacket : IMessage<GCAuthSuccessPacket>
    {
        private static readonly MessageParser<GCAuthSuccessPacket> _parser = new MessageParser<GCAuthSuccessPacket>(() => new GCAuthSuccessPacket());
        
        public static MessageParser<GCAuthSuccessPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCAuthSuccessPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint login_key_;
        public uint LoginKey
        {
            get { return login_key_; }
            set { login_key_ = value; }
        }

        private bool result_;
        public bool Result
        {
            get { return result_; }
            set { result_ = value; }
        }

        public GCAuthSuccessPacket Clone() { return new GCAuthSuccessPacket(this); }

        public GCAuthSuccessPacket(GCAuthSuccessPacket other) : this()
        {
            login_key_ = other.login_key_;
            result_ = other.result_;
        }

        public override bool Equals(object other) { return Equals(other as GCAuthSuccessPacket); }
        
        public bool Equals(GCAuthSuccessPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCAuthSuccessPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
