// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGPartySetStatePacket : IMessage<CGPartySetStatePacket>
    {
        private static readonly MessageParser<CGPartySetStatePacket> _parser = new MessageParser<CGPartySetStatePacket>(() => new CGPartySetStatePacket());
        
        public static MessageParser<CGPartySetStatePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGPartySetStatePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint pid_;
        public uint Pid
        {
            get { return pid_; }
            set { pid_ = value; }
        }

        private uint role_;
        public uint Role
        {
            get { return role_; }
            set { role_ = value; }
        }

        private bool flag_;
        public bool Flag
        {
            get { return flag_; }
            set { flag_ = value; }
        }

        public CGPartySetStatePacket Clone() { return new CGPartySetStatePacket(this); }

        public CGPartySetStatePacket(CGPartySetStatePacket other) : this()
        {
            pid_ = other.pid_;
            role_ = other.role_;
            flag_ = other.flag_;
        }

        public override bool Equals(object other) { return Equals(other as CGPartySetStatePacket); }
        
        public bool Equals(CGPartySetStatePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGPartySetStatePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
